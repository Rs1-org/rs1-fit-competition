namespace Competition.Application.DTOs.StatisticDto;

/// <summary>Goals in one round of one season; Label tells rounds of different seasons/competitions apart.</summary>
public record RoundGoalsDto(int RoundNumber, string RoundName, int Matches, int Goals,
    string? SeasonName, string? CompetitionName, string Label);

public record TeamResultsDto(string SelectionPublicId, string SelectionName,
    int Played, int Wins, int Draws, int Losses, int GoalsFor, int GoalsAgainst, int Points);

public record TeamShotsDto(string SelectionPublicId, string SelectionName,
    int Matches, double AverageShots, double AverageShotsOnTarget, double AveragePossession);

public class StatisticChartsDto
{
    public IReadOnlyList<RoundGoalsDto> GoalsPerRound { get; init; } = [];
    public IReadOnlyList<TeamResultsDto> TeamResults { get; init; } = [];
    public IReadOnlyList<TeamShotsDto> TeamShots { get; init; } = [];
}
