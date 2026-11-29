using Competition.Application.Commands.MatchCommands.Update;
using Competition.Application.DTOs.MatchDto;
using Competition.Application.Interfaces;
using Competition.Application.Live;
using Competition.Domain.Entities;
using Competition.Domain.Entities.CompetitionEntities;
using Competition.Domain.Entities.MatchEntities;
using Competition.Tests.Infrastructure;
using FluentAssertions;
using MediatR;
using Moq;
using NodaTime;
using Xunit;
using FluentValidationException = FluentValidation.ValidationException;
using Match = Competition.Domain.Entities.MatchEntities.Match;

namespace Competition.Tests.UnitTests.Matches;

/// <summary>COMP-162: home/away team cannot change once a match has a lineup or events.</summary>
public class UpdateMatchTeamGuardTests : BaseUnitTest
{
    private readonly Mock<IMatch> _matches = new();
    private readonly Mock<IPublicIdLookup> _lookup = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPublisher> _publisher = new();

    private readonly Match _match = new()
    {
        Id = Guid.NewGuid(),
        PublicId = BaseEntity.NewPublicId(),
        Slug = "zeljeznicar-sarajevo",
        Date = Instant.FromUtc(2026, 12, 1, 18, 0),
        StatusId = Guid.NewGuid(),
        StadiumId = Guid.NewGuid(),
        HomeSelectionId = Guid.NewGuid(),
        AwaySelectionId = Guid.NewGuid()
    };

    private readonly string _homePublicId = BaseEntity.NewPublicId();
    private readonly string _awayPublicId = BaseEntity.NewPublicId();
    private readonly string _otherPublicId = BaseEntity.NewPublicId();

    public UpdateMatchTeamGuardTests()
    {
        _matches.Setup(m => m.GetBySlugAsync(_match.Slug!, It.IsAny<CancellationToken>())).ReturnsAsync(_match);
        _lookup.Setup(l => l.GetRequiredIdAsync<MatchStatus>(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(_match.StatusId);
        _lookup.Setup(l => l.GetRequiredIdAsync<Stadium>(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(_match.StadiumId);
        _lookup.Setup(l => l.GetOptionalIdAsync<Selection>(_homePublicId, It.IsAny<CancellationToken>())).ReturnsAsync(_match.HomeSelectionId);
        _lookup.Setup(l => l.GetOptionalIdAsync<Selection>(_awayPublicId, It.IsAny<CancellationToken>())).ReturnsAsync(_match.AwaySelectionId);
        _lookup.Setup(l => l.GetOptionalIdAsync<Selection>(_otherPublicId, It.IsAny<CancellationToken>())).ReturnsAsync(Guid.NewGuid());
        _lookup.Setup(l => l.GetOptionalIdAsync<Selection>(null, It.IsAny<CancellationToken>())).ReturnsAsync((Guid?)null);
        MapperMock.Setup(m => m.Map<MatchDetailsDto>(It.IsAny<object>())).Returns(new MatchDetailsDto());
    }

    private UpdateMatchCommandHandler Handler() =>
        new(_matches.Object, _lookup.Object, _unitOfWork.Object, Mapper, _publisher.Object);

    private UpdateMatchCommand Command(string? home, string? away) => new()
    {
        Slug = _match.Slug!,
        Date = new DateTime(2026, 12, 1, 18, 0, 0, DateTimeKind.Utc),
        StatusPublicId = BaseEntity.NewPublicId(),
        StadiumPublicId = BaseEntity.NewPublicId(),
        HomeSelectionPublicId = home,
        AwaySelectionPublicId = away
    };

    private void HasLineupOrEvents(bool value) =>
        _matches.Setup(m => m.HasLineupOrEventsAsync(_match.Id, It.IsAny<CancellationToken>())).ReturnsAsync(value);

    private async Task ShouldBlock(UpdateMatchCommand command)
    {
        var originalHome = _match.HomeSelectionId;
        var originalAway = _match.AwaySelectionId;

        (await FluentActions.Invoking(() => Handler().Handle(command, CancellationToken.None))
                .Should().ThrowAsync<FluentValidationException>())
            .Which.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateMatchCommand.HomeSelectionPublicId)
                && e.ErrorMessage == UpdateMatchCommandHandler.TeamsLockedMessage);

        _match.HomeSelectionId.Should().Be(originalHome);
        _match.AwaySelectionId.Should().Be(originalAway);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _publisher.Verify(p => p.Publish(It.IsAny<MatchChangedNotification>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangingHomeTeam_WithLineupOrEvents_ShouldThrowAndNotSave()
    {
        HasLineupOrEvents(true);
        await ShouldBlock(Command(_otherPublicId, _awayPublicId));
    }

    [Fact]
    public async Task ChangingAwayTeam_WithLineupOrEvents_ShouldThrowAndNotSave()
    {
        HasLineupOrEvents(true);
        await ShouldBlock(Command(_homePublicId, _otherPublicId));
    }

    [Fact]
    public async Task SwappingTeams_WithLineupOrEvents_ShouldThrowAndNotSave()
    {
        HasLineupOrEvents(true);
        await ShouldBlock(Command(_awayPublicId, _homePublicId));
    }

    [Fact]
    public async Task ClearingATeam_WithLineupOrEvents_ShouldThrowAndNotSave()
    {
        HasLineupOrEvents(true);
        await ShouldBlock(Command(_homePublicId, null));
    }

    [Fact]
    public async Task SameTeams_WithLineupOrEvents_ShouldSaveOtherChanges()
    {
        HasLineupOrEvents(true);
        var command = Command(_homePublicId, _awayPublicId);
        command.FollowersCount = 42;

        var result = await Handler().Handle(command, CancellationToken.None);

        _match.FollowersCount.Should().Be(42);
        result.TeamsLocked.Should().BeTrue();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangingTeam_WithoutLineupOrEvents_ShouldSave()
    {
        HasLineupOrEvents(false);
        var newHomeId = Guid.NewGuid();
        _lookup.Setup(l => l.GetOptionalIdAsync<Selection>(_otherPublicId, It.IsAny<CancellationToken>())).ReturnsAsync(newHomeId);

        var result = await Handler().Handle(Command(_otherPublicId, _awayPublicId), CancellationToken.None);

        _match.HomeSelectionId.Should().Be(newHomeId);
        result.TeamsLocked.Should().BeFalse();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
