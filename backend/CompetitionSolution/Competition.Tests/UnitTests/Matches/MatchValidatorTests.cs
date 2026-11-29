using Competition.Application.Commands.MatchCommands.Create;
using Competition.Application.Commands.MatchCommands.Import;
using Competition.Application.Commands.MatchCommands.Update;
using Competition.Application.Commands.MatchCommands.Validators;
using Competition.Application.Interfaces;
using FluentAssertions;
using FluentValidation.Results;
using Moq;
using Xunit;

namespace Competition.Tests.UnitTests.Matches;

/// <summary>COMP-77 / COMP-162: business rules in the Match create/update/import validators.</summary>
public class MatchValidatorTests
{
    private const string Scheduled = "00000000000000000000000000000001";
    private const string Live = "00000000000000000000000000000002";
    private const string HalfTime = "00000000000000000000000000000003";
    private const string Finished = "00000000000000000000000000000004";
    private const string Postponed = "00000000000000000000000000000005";
    private const string Cancelled = "00000000000000000000000000000006";

    private readonly Mock<IMatchStatus> _statuses = new();

    public MatchValidatorTests()
    {
        // The status PublicId resolves to the seeded slug; anything else is an unknown status.
        foreach (var (id, slug) in new[]
                 {
                     (Scheduled, "scheduled"), (Live, "live"), (HalfTime, "half-time"),
                     (Finished, "finished"), (Postponed, "postponed"), (Cancelled, "cancelled")
                 })
            _statuses.Setup(s => s.GetSlugByPublicIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(slug);
    }

    private static string NewPublicId() => Guid.NewGuid().ToString("N");

    private Task<ValidationResult> Validate(CreateMatchCommand command) =>
        new CreateMatchCommandValidator(_statuses.Object).ValidateAsync(command);

    private Task<ValidationResult> Validate(UpdateMatchCommand command) =>
        new UpdateMatchCommandValidator(_statuses.Object).ValidateAsync(command);

    private static CreateMatchCommand ValidCreate() => new()
    {
        Slug = "zeljeznicar-sarajevo",
        Date = DateTime.UtcNow.AddDays(7),
        StatusPublicId = Scheduled,
        StadiumPublicId = NewPublicId(),
        HomeSelectionPublicId = NewPublicId(),
        AwaySelectionPublicId = NewPublicId(),
        FollowersCount = 0
    };

    private static UpdateMatchCommand ValidUpdate() => new()
    {
        Slug = "zeljeznicar-sarajevo",
        Date = DateTime.UtcNow.AddDays(-1),
        StatusPublicId = Finished,
        StadiumPublicId = NewPublicId(),
        HomeScore = 2,
        AwayScore = 1,
        HalfHomeScore = 1,
        HalfAwayScore = 0
    };

    private static UpdateMatchCommand WithoutScore(UpdateMatchCommand command)
    {
        command.HomeScore = command.AwayScore = command.HalfHomeScore = command.HalfAwayScore = null;
        return command;
    }

    // ---------- Create ----------

    [Fact]
    public async Task Create_ValidCommand_ShouldPass()
    {
        (await Validate(ValidCreate())).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Create_SameHomeAndAwaySelection_ShouldFail()
    {
        var command = ValidCreate();
        command.AwaySelectionPublicId = command.HomeSelectionPublicId;

        var result = await Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Home and away selection must be different.");
    }

    [Fact]
    public async Task Create_NoSelectionsYet_ShouldPass()
    {
        var command = ValidCreate();
        command.HomeSelectionPublicId = null;
        command.AwaySelectionPublicId = null;

        (await Validate(command)).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Create_MissingStatus_ShouldFail()
    {
        var command = ValidCreate();
        command.StatusPublicId = "";

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateMatchCommand.StatusPublicId));
    }

    [Fact]
    public async Task Create_MissingStadium_ShouldFail()
    {
        var command = ValidCreate();
        command.StadiumPublicId = "";

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateMatchCommand.StadiumPublicId));
    }

    [Fact]
    public async Task Create_DateInThePast_ShouldFail()
    {
        var command = ValidCreate();
        command.Date = DateTime.UtcNow.AddHours(-1);

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateMatchCommand.Date));
    }

    [Fact]
    public async Task Create_NegativeFollowers_ShouldFail()
    {
        var command = ValidCreate();
        command.FollowersCount = -1;

        (await Validate(command)).IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Create_AsFinished_ShouldFail()
    {
        var command = ValidCreate();
        command.StatusPublicId = Finished;

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateMatchCommand.StatusPublicId)
            && e.ErrorMessage.StartsWith("A new match cannot be created as finished"));
    }

    [Theory]
    [InlineData(Live)]
    [InlineData(Postponed)]
    public async Task Create_WithStatusThatNeedsNoScore_ShouldPass(string status)
    {
        var command = ValidCreate();
        command.StatusPublicId = status;

        (await Validate(command)).IsValid.Should().BeTrue();
    }

    // ---------- Update ----------

    [Fact]
    public async Task Update_FinishedMatchWithScores_ShouldPass()
    {
        (await Validate(ValidUpdate())).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Update_HalfTimeScoreAboveFullTime_ShouldFail()
    {
        var command = ValidUpdate();
        command.HalfHomeScore = 3;

        var result = await Validate(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "Half-time home score cannot exceed full-time home score.");
    }

    [Fact]
    public async Task Update_OnlyOneScoreSet_ShouldFail()
    {
        var command = ValidUpdate();
        command.StatusPublicId = Live;
        command.AwayScore = null;
        command.HalfHomeScore = null;
        command.HalfAwayScore = null;

        var result = await Validate(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "HomeScore and AwayScore must both be set or both be null.");
    }

    [Fact]
    public async Task Update_SameHomeAndAwaySelection_ShouldFail()
    {
        var command = ValidUpdate();
        command.HomeSelectionPublicId = command.AwaySelectionPublicId = NewPublicId();

        (await Validate(command)).IsValid.Should().BeFalse();
    }

    // ---------- Update: score tied to status (COMP-162) ----------

    [Theory]
    [InlineData(Scheduled, "scheduled")]
    [InlineData(Postponed, "postponed")]
    [InlineData(Cancelled, "cancelled")]
    public async Task Update_StatusWithoutScore_WithScore_ShouldFail(string status, string name)
    {
        var command = ValidUpdate();
        command.StatusPublicId = status;

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateMatchCommand.HomeScore)
            && e.ErrorMessage == $"A {name} match cannot have a score.");
    }

    [Fact]
    public async Task Update_ScheduledWithOnlyHalfTimeScore_ShouldFail()
    {
        var command = WithoutScore(ValidUpdate());
        command.StatusPublicId = Scheduled;
        command.HalfHomeScore = 0;
        command.HalfAwayScore = 0;

        (await Validate(command)).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(Scheduled)]
    [InlineData(Postponed)]
    [InlineData(Cancelled)]
    [InlineData(Live)]
    [InlineData(HalfTime)]
    public async Task Update_StatusWithoutRequiredScore_WithoutScore_ShouldPass(string status)
    {
        var command = WithoutScore(ValidUpdate());
        command.StatusPublicId = status;

        (await Validate(command)).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(Live)]
    [InlineData(HalfTime)]
    public async Task Update_LiveOrHalfTime_WithScore_ShouldPass(string status)
    {
        var command = ValidUpdate();
        command.StatusPublicId = status;

        (await Validate(command)).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Update_FinishedWithoutScore_ShouldFail()
    {
        var command = WithoutScore(ValidUpdate());

        var result = await Validate(command);

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateMatchCommand.HomeScore)
            && e.ErrorMessage == "A finished match needs a full-time score.");
    }

    [Fact]
    public async Task Update_FinishedWithOnlyHalfTimeScore_ShouldFail()
    {
        var command = WithoutScore(ValidUpdate());
        command.HalfHomeScore = 1;
        command.HalfAwayScore = 0;

        (await Validate(command)).Errors.Should().Contain(e => e.ErrorMessage == "A finished match needs a full-time score.");
    }

    [Fact]
    public async Task Update_UnknownStatus_LeavesScoreRuleToTheHandler()
    {
        var command = ValidUpdate();
        command.StatusPublicId = NewPublicId();

        (await Validate(command)).IsValid.Should().BeTrue();
    }

    // ---------- Import row: same rule by status name (COMP-162) ----------

    [Theory]
    [InlineData("Scheduled", 1, 0, false)]
    [InlineData("Postponed", 1, 0, false)]
    [InlineData("Cancelled", 1, 0, false)]
    [InlineData("Scheduled", null, null, true)]
    [InlineData("Live", 1, 0, true)]
    [InlineData("HalfTime", null, null, true)]
    [InlineData("Finished", 2, 1, true)]
    [InlineData("Finished", null, null, false)]
    public void ImportRow_ScoreMustFitStatus(string status, int? home, int? away, bool valid)
    {
        var row = new MatchImportRow(status, "Koševo", "A", "B", home, away, null, null, 0);

        new MatchImportRowValidator().Validate(row).IsValid.Should().Be(valid);
    }
}
