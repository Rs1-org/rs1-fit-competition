using Competition.Application.Commands.MatchCommands.Create;
using Competition.Application.Commands.MatchCommands.Delete;
using Competition.Application.Commands.MatchCommands.Import;
using Competition.Application.Commands.MatchCommands.Update;
using Competition.Application.Common.ImportExport;
using Competition.Application.Common.Validation;
using Competition.Application.Interfaces;
using FluentValidation;

namespace Competition.Application.Commands.MatchCommands.Validators;

public class CreateMatchCommandValidator : AbstractValidator<CreateMatchCommand>
{
    public CreateMatchCommandValidator(IMatchStatus statuses)
    {
        // Optional: the handler generates one from the teams and date when it is left empty,
        // and rejects a provided slug that is already taken.
        RuleFor(x => x.Slug)
            .MaximumLength(200)
            .Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage("Slug may contain only lowercase letters, digits and single dashes.")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.Date)
            .NotEmpty()
            .Must(d => d > DateTime.UtcNow)
            .WithMessage("Match date must be in the future for a new match.");

        RuleFor(x => x.StatusPublicId)
            .MustBeValidPublicId()
            // A new match has no score, so it cannot start as finished (COMP-162).
            .MustAsync(async (publicId, ct) =>
                MatchScoreRules.ForStatus(await statuses.GetSlugByPublicIdAsync(publicId, ct)) != ScoreRule.Required)
            .WithMessage(MatchScoreRules.FinishedOnCreateMessage);

        RuleFor(x => x.StadiumPublicId)
            .MustBeValidPublicId();
        RuleFor(x => x.HomeSelectionPublicId)
            .MustBeValidPublicId()
            .When(x => x.HomeSelectionPublicId is not null);
        RuleFor(x => x.AwaySelectionPublicId)
            .MustBeValidPublicId()
            .When(x => x.AwaySelectionPublicId is not null);
        RuleFor(x => x.RoundPublicId)
            .MustBeValidPublicId()
            .When(x => x.RoundPublicId is not null);

        RuleFor(x => x.FollowersCount)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x)
            .Must(x => x.HomeSelectionPublicId != x.AwaySelectionPublicId || x.HomeSelectionPublicId is null)
            .WithMessage("Home and away selection must be different.");
    }
}

public class UpdateMatchCommandValidator : AbstractValidator<UpdateMatchCommand>
{
    public UpdateMatchCommandValidator(IMatchStatus statuses)
    {
        RuleFor(x => x.Slug)
            .NotEmpty();

        RuleFor(x => x.StatusPublicId)
            .MustBeValidPublicId();

        RuleFor(x => x.StadiumPublicId)
            .MustBeValidPublicId();
        RuleFor(x => x.HomeSelectionPublicId)
            .MustBeValidPublicId()
            .When(x => x.HomeSelectionPublicId is not null);
        RuleFor(x => x.AwaySelectionPublicId)
            .MustBeValidPublicId()
            .When(x => x.AwaySelectionPublicId is not null);
        RuleFor(x => x.RoundPublicId)
            .MustBeValidPublicId()
            .When(x => x.RoundPublicId is not null);

        RuleFor(x => x.FollowersCount)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.HomeScore)
            .GreaterThanOrEqualTo(0)
            .When(x => x.HomeScore.HasValue);

        RuleFor(x => x.AwayScore)
            .GreaterThanOrEqualTo(0)
            .When(x => x.AwayScore.HasValue);

        RuleFor(x => x)
            .Must(x => x.HomeScore.HasValue == x.AwayScore.HasValue)
            .WithMessage("HomeScore and AwayScore must both be set or both be null.");

        RuleFor(x => x.HalfHomeScore)
            .GreaterThanOrEqualTo(0)
            .When(x => x.HalfHomeScore.HasValue)
            .LessThanOrEqualTo(x => x.HomeScore ?? int.MaxValue)
            .When(x => x.HalfHomeScore.HasValue && x.HomeScore.HasValue)
            .WithMessage("Half-time home score cannot exceed full-time home score.");

        RuleFor(x => x.HalfAwayScore)
            .GreaterThanOrEqualTo(0)
            .When(x => x.HalfAwayScore.HasValue)
            .LessThanOrEqualTo(x => x.AwayScore ?? int.MaxValue)
            .When(x => x.HalfAwayScore.HasValue && x.AwayScore.HasValue)
            .WithMessage("Half-time away score cannot exceed full-time away score.");

        RuleFor(x => x)
            .Must(x => x.HalfHomeScore.HasValue == x.HalfAwayScore.HasValue)
            .WithMessage("HalfHomeScore and HalfAwayScore must both be set or both be null.");

        // Score tied to status (COMP-162): scheduled/postponed/cancelled → no score,
        // live/half-time → optional, finished → full-time score required.
        RuleFor(x => x.HomeScore)
            .CustomAsync(async (_, context, ct) =>
            {
                var x = context.InstanceToValidate;
                var slug = await statuses.GetSlugByPublicIdAsync(x.StatusPublicId, ct);
                var error = MatchScoreRules.Check(slug, x.HomeScore, x.AwayScore, x.HalfHomeScore, x.HalfAwayScore);
                if (error is not null) context.AddFailure(nameof(UpdateMatchCommand.HomeScore), error);
            });

        RuleFor(x => x)
            .Must(x => x.HomeSelectionPublicId != x.AwaySelectionPublicId || x.HomeSelectionPublicId is null)
            .WithMessage("Home and away selection must be different.");
    }
}

public class ImportMatchesCommandValidator : AbstractValidator<ImportMatchesCommand>
{
    public ImportMatchesCommandValidator()
    {
        RuleFor(x => x.File).MustBeImportFile();
    }
}

public class MatchImportRowValidator : AbstractValidator<MatchImportRow>
{
    public MatchImportRowValidator()
    {
        RuleFor(x => x.Status).NotEmpty();
        RuleFor(x => x.Stadium).NotEmpty();
        RuleFor(x => x.AwayTeam)
            .NotEqual(x => x.HomeTeam, StringComparer.OrdinalIgnoreCase)
            .When(x => x.HomeTeam.Length > 0)
            .WithMessage("Home and away team must be different.");
        RuleFor(x => x.FollowersCount).GreaterThanOrEqualTo(0);
        // Same score/status rule as UpdateMatchCommandValidator, here by status name (COMP-162).
        RuleFor(x => x.HomeScore)
            .Custom((_, context) =>
            {
                var x = context.InstanceToValidate;
                var error = MatchScoreRules.Check(x.Status, x.HomeScore, x.AwayScore, x.HalfHomeScore, x.HalfAwayScore);
                if (error is not null) context.AddFailure(nameof(MatchImportRow.HomeScore), error);
            });
        RuleFor(x => x.HomeScore).GreaterThanOrEqualTo(0).When(x => x.HomeScore.HasValue);
        RuleFor(x => x.AwayScore).GreaterThanOrEqualTo(0).When(x => x.AwayScore.HasValue);
        RuleFor(x => x.HalfHomeScore).GreaterThanOrEqualTo(0).When(x => x.HalfHomeScore.HasValue);
        RuleFor(x => x.HalfAwayScore).GreaterThanOrEqualTo(0).When(x => x.HalfAwayScore.HasValue);
        RuleFor(x => x.AwayScore)
            .Must((row, away) => row.HomeScore.HasValue == away.HasValue)
            .WithMessage("HomeScore and AwayScore must both be set or both be empty.");
        RuleFor(x => x.HalfAwayScore)
            .Must((row, away) => row.HalfHomeScore.HasValue == away.HasValue)
            .WithMessage("HalfHomeScore and HalfAwayScore must both be set or both be empty.");
        RuleFor(x => x.HalfHomeScore)
            .LessThanOrEqualTo(x => x.HomeScore)
            .When(x => x.HalfHomeScore.HasValue && x.HomeScore.HasValue)
            .WithMessage("Half-time home score cannot exceed full-time home score.");
        RuleFor(x => x.HalfAwayScore)
            .LessThanOrEqualTo(x => x.AwayScore)
            .When(x => x.HalfAwayScore.HasValue && x.AwayScore.HasValue)
            .WithMessage("Half-time away score cannot exceed full-time away score.");
    }
}

public class DeleteMatchCommandValidator : AbstractValidator<DeleteMatchCommand>
{
    public DeleteMatchCommandValidator()
    {
        RuleFor(x => x.PublicId)
            .MustBeValidPublicId();
    }
}
