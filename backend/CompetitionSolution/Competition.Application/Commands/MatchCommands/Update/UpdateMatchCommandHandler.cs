using AutoMapper;
using Competition.Application.DTOs.MatchDto;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Domain.Entities;
using Competition.Domain.Entities.CompetitionEntities;
using Competition.Domain.Entities.MatchEntities;
using MediatR;
using NodaTime;
using Competition.Application.Live;

namespace Competition.Application.Commands.MatchCommands.Update;

public class UpdateMatchCommandHandler : IRequestHandler<UpdateMatchCommand, MatchDetailsDto>
{
    public const string TeamsLockedMessage = "Teams cannot be changed after a lineup or events have been added to this match.";

    private readonly IMatch _match;
    private readonly IPublicIdLookup _lookup;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPublisher _publisher;

    public UpdateMatchCommandHandler(IMatch match, IPublicIdLookup lookup, IUnitOfWork unitOfWork, IMapper mapper, IPublisher publisher)
    {
        _match = match;
        _lookup = lookup;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<MatchDetailsDto> Handle(UpdateMatchCommand request, CancellationToken cancellationToken)
    {
        var match = await _match.GetBySlugAsync(request.Slug, cancellationToken)
            ?? throw new KeyNotFoundException($"Match with slug '{request.Slug}' not found.");

        // PublicId → internal Id; unknown references end as 404 before anything is saved.
        var statusId = await _lookup.GetRequiredIdAsync<MatchStatus>(request.StatusPublicId, cancellationToken);
        var stadiumId = await _lookup.GetRequiredIdAsync<Stadium>(request.StadiumPublicId, cancellationToken);
        var homeSelectionId = await _lookup.GetOptionalIdAsync<Selection>(request.HomeSelectionPublicId, cancellationToken);
        var awaySelectionId = await _lookup.GetOptionalIdAsync<Selection>(request.AwaySelectionPublicId, cancellationToken);
        var roundId = await _lookup.GetOptionalIdAsync<Round>(request.RoundPublicId, cancellationToken);

        // Lineups and events belong to the selections that play; swapping a team would leave them on the wrong side.
        var teamsLocked = await _match.HasLineupOrEventsAsync(match.Id, cancellationToken);
        var teamsChanged = match.HomeSelectionId != homeSelectionId || match.AwaySelectionId != awaySelectionId;
        if (teamsChanged && teamsLocked)
            throw BusinessRule.Violation(nameof(request.HomeSelectionPublicId), TeamsLockedMessage);

        match.Date = Instant.FromDateTimeUtc(DateTime.SpecifyKind(request.Date, DateTimeKind.Utc));
        match.FollowersCount = request.FollowersCount;
        match.HomeScore = request.HomeScore;
        match.AwayScore = request.AwayScore;
        match.HalfHomeScore = request.HalfHomeScore;
        match.HalfAwayScore = request.HalfAwayScore;
        match.IsPostponed = request.IsPostponed;
        match.StatusId = statusId;
        match.StadiumId = stadiumId;
        match.HomeSelectionId = homeSelectionId;
        match.AwaySelectionId = awaySelectionId;
        match.RoundId = roundId;

        await _match.UpdateAsync(match, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _publisher.Publish(new MatchChangedNotification(match.PublicId, "match"), cancellationToken);

        var updated = await _match.GetBySlugAsync(match.Slug!, cancellationToken);
        var dto = _mapper.Map<MatchDetailsDto>(updated);
        dto.TeamsLocked = teamsLocked;
        return dto;
    }
}
