// <copyright file="AthleteResultDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// One result of an athlete, with its competition and its rank.
/// </summary>
public sealed record AthleteResultDto
{
    /// <summary>
    /// Gets the competition identifier.
    /// </summary>
    public required int CompetitionId { get; init; }

    /// <summary>
    /// Gets the competition name.
    /// </summary>
    public required string CompetitionName { get; init; }

    /// <summary>
    /// Gets the league of the competition.
    /// </summary>
    public required string League { get; init; }

    /// <summary>
    /// Gets the competition date.
    /// </summary>
    public required DateTime Date { get; init; }

    /// <summary>
    /// Gets the season of the competition, or <c>null</c> when it is not linked to one.
    /// </summary>
    public required SeasonDto? Season { get; init; }

    /// <summary>
    /// Gets the club the athlete lifted for.
    /// </summary>
    public string? Club { get; init; }

    /// <summary>
    /// Gets the category, as written by Scoresheet (age group, sex, weight class).
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Gets the series.
    /// </summary>
    public string? Serie { get; init; }

    /// <summary>
    /// Gets the body weight, in kilograms, or <c>null</c> when the athlete did not weigh in.
    /// </summary>
    public decimal? BodyWeight { get; init; }

    /// <summary>
    /// Gets the first snatch attempt: negative when missed, 0 or <c>null</c> when not taken.
    /// </summary>
    public int? Snatch1 { get; init; }

    /// <summary>
    /// Gets the second snatch attempt.
    /// </summary>
    public int? Snatch2 { get; init; }

    /// <summary>
    /// Gets the third snatch attempt.
    /// </summary>
    public int? Snatch3 { get; init; }

    /// <summary>
    /// Gets the best snatch, as given by Scoresheet.
    /// </summary>
    public int? BestSnatch { get; init; }

    /// <summary>
    /// Gets the first clean and jerk attempt: negative when missed, 0 or <c>null</c> when not taken.
    /// </summary>
    public int? Cj1 { get; init; }

    /// <summary>
    /// Gets the second clean and jerk attempt.
    /// </summary>
    public int? Cj2 { get; init; }

    /// <summary>
    /// Gets the third clean and jerk attempt.
    /// </summary>
    public int? Cj3 { get; init; }

    /// <summary>
    /// Gets the best clean and jerk, as given by Scoresheet.
    /// </summary>
    public int? BestCj { get; init; }

    /// <summary>
    /// Gets the total.
    /// </summary>
    public int? Total { get; init; }

    /// <summary>
    /// Gets the IWF points.
    /// </summary>
    public decimal? Iwf { get; init; }

    /// <summary>
    /// Gets the rank by total among the results of the same category and series, or <c>null</c> without a total.
    /// Equal totals share a rank.
    /// </summary>
    public int? Rank { get; init; }
}
