using Competition.Application.Auth.Interfaces;
using Competition.Application.Interfaces;
using Competition.Application.Payments;
using Competition.Domain.Entities;
using Competition.Domain.Entities.Payments;
using MediatR;
using Microsoft.Extensions.Logging;
using NodaTime;

namespace Competition.Application.Commands.PaymentCommands;

public record CreateCheckoutSessionCommand(int Months) : IRequest<CheckoutSessionDto>;

public class CreateCheckoutSessionCommandHandler(ICurrentUser currentUser, IPaymentStore store, IPaymentGateway gateway, IUnitOfWork unit)
    : IRequestHandler<CreateCheckoutSessionCommand, CheckoutSessionDto>
{
    public async Task<CheckoutSessionDto> Handle(CreateCheckoutSessionCommand request, CancellationToken cancellationToken)
    {
        var user = await store.FindUserAsync(currentUser.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("Sign in is required.");

        // The transaction is saved first, so every Stripe session points back at a row that already exists.
        var pricing = gateway.GetPricing();
        var payment = new PaymentTransaction
        {
            PublicId = BaseEntity.NewPublicId(), UserId = user.Id, Months = request.Months,
            AmountCents = pricing.MonthlyPriceCents * request.Months, Currency = pricing.Currency,
        };
        await store.AddAsync(payment, cancellationToken);
        await unit.SaveChangesAsync(cancellationToken);

        CheckoutSession session;
        try
        {
            session = await gateway.CreateCheckoutAsync(payment.PublicId, user.Email, request.Months, cancellationToken);
        }
        catch
        {
            payment.Status = PaymentStatus.Failed;
            // Not the request token: a cancelled request must still leave the row marked Failed.
            await unit.SaveChangesAsync(CancellationToken.None);
            throw;
        }

        // If this save fails the webhook still finds the row by its reference and fills in the session id.
        payment.StripeSessionId = session.SessionId;
        payment.AmountCents = session.AmountCents;
        payment.Currency = session.Currency;
        await unit.SaveChangesAsync(cancellationToken);
        return new CheckoutSessionDto(session.Url);
    }
}

public record HandleStripeWebhookCommand(string Payload, string Signature) : IRequest<Unit>;

public class HandleStripeWebhookCommandHandler(
    IPaymentStore store, IPaymentGateway gateway, IUnitOfWork unit, IClock clock, ILogger<HandleStripeWebhookCommandHandler> logger)
    : IRequestHandler<HandleStripeWebhookCommand, Unit>
{
    public async Task<Unit> Handle(HandleStripeWebhookCommand request, CancellationToken cancellationToken)
    {
        var stripeEvent = gateway.ParseWebhook(request.Payload, request.Signature);
        if (stripeEvent is null) return Unit.Value;

        var payment = await store.FindForWebhookAsync(stripeEvent.ClientReferenceId, stripeEvent.SessionId, cancellationToken);
        if (payment is null || (payment.StripeSessionId is not null && payment.StripeSessionId != stripeEvent.SessionId))
        {
            await RecordUnmatchedAsync(stripeEvent, cancellationToken);
            return Unit.Value;
        }

        // The session id is missing when the save after creating the session failed.
        var backfilled = payment.StripeSessionId is null;
        payment.StripeSessionId = stripeEvent.SessionId;

        // Stripe redelivers events, so anything already settled is left alone. A Failed row can still be
        // settled: the gateway call may have timed out after Stripe created the session.
        if (payment.Status is not (PaymentStatus.Pending or PaymentStatus.Failed))
        {
            if (backfilled) await unit.SaveChangesAsync(cancellationToken);
            // Money taken on a row already closed as Expired must not be dropped.
            if (payment.Status == PaymentStatus.Expired && stripeEvent.Outcome == PaymentWebhookOutcome.Paid)
                await RecordUnmatchedAsync(stripeEvent, cancellationToken);
            return Unit.Value;
        }

        if (stripeEvent.Outcome == PaymentWebhookOutcome.Paid)
        {
            var now = clock.GetCurrentInstant();
            payment.Status = PaymentStatus.Paid;
            payment.PaidAt = now;
            payment.StripePaymentIntentId = stripeEvent.PaymentIntentId;
            payment.User.PremiumUntil = PremiumPlan.Extend(payment.User.PremiumUntil, now, payment.Months);
        }
        else
            payment.Status = PaymentStatus.Expired;

        // A lost concurrency race surfaces as a 500, so Stripe retries and hits the settled check above.
        await unit.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task RecordUnmatchedAsync(PaymentWebhookEvent stripeEvent, CancellationToken cancellationToken)
    {
        // Nothing was charged on an expired session, so there is nothing to review.
        if (stripeEvent.Outcome != PaymentWebhookOutcome.Paid)
        {
            logger.LogInformation("Stripe session {SessionId} expired without a matching transaction.", stripeEvent.SessionId);
            return;
        }
        if (await store.UnmatchedExistsAsync(stripeEvent.SessionId, cancellationToken)) return;

        logger.LogWarning(
            "Paid Stripe session {SessionId} (reference {Reference}) matches no payment transaction; saved for manual review.",
            stripeEvent.SessionId, stripeEvent.ClientReferenceId);
        await store.AddUnmatchedAsync(new UnmatchedPayment
        {
            StripeSessionId = stripeEvent.SessionId, ClientReferenceId = stripeEvent.ClientReferenceId,
            StripePaymentIntentId = stripeEvent.PaymentIntentId, AmountCents = stripeEvent.AmountCents,
            Currency = stripeEvent.Currency, CustomerEmail = stripeEvent.CustomerEmail,
            ReceivedAt = clock.GetCurrentInstant(),
        }, cancellationToken);
        // A concurrent duplicate hits the unique session index and returns 500, so Stripe retries into the check above.
        await unit.SaveChangesAsync(cancellationToken);
    }
}
