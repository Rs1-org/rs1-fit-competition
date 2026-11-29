namespace Competition.Application.Common.Validation;

public enum ScoreRule
{
    /// <summary>Status not one of the seeded ones; no score rule applies.</summary>
    Unknown,
    NotAllowed,
    Optional,
    Required
}

/// <summary>
/// Ties the score to the match status (COMP-162). Works with the seeded slug ("half-time")
/// and the status name ("HalfTime"), so update/create (slug) and CSV import (name) share it.
/// </summary>
public static class MatchScoreRules
{
    public const string ScoreNotAllowedMessage = "A {0} match cannot have a score.";
    public const string ScoreRequiredMessage = "A finished match needs a full-time score.";
    public const string FinishedOnCreateMessage = "A new match cannot be created as finished. Create it and enter the score when you edit it.";

    public static ScoreRule ForStatus(string? slugOrName)
    {
        var key = (slugOrName ?? string.Empty).Replace("-", string.Empty).Trim().ToLowerInvariant();
        return key switch
        {
            "scheduled" or "postponed" or "cancelled" => ScoreRule.NotAllowed,
            "live" or "halftime" => ScoreRule.Optional,
            "finished" => ScoreRule.Required,
            _ => ScoreRule.Unknown
        };
    }

    /// <summary>Null when the scores fit the status, otherwise the error message.</summary>
    public static string? Check(string? slugOrName, int? homeScore, int? awayScore, int? halfHomeScore, int? halfAwayScore)
    {
        switch (ForStatus(slugOrName))
        {
            case ScoreRule.NotAllowed when homeScore.HasValue || awayScore.HasValue || halfHomeScore.HasValue || halfAwayScore.HasValue:
                return string.Format(ScoreNotAllowedMessage, (slugOrName ?? string.Empty).Replace("-", string.Empty).ToLowerInvariant());
            case ScoreRule.Required when !homeScore.HasValue || !awayScore.HasValue:
                return ScoreRequiredMessage;
            default:
                return null;
        }
    }
}
