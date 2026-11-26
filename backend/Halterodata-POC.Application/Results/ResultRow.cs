// <copyright file="ResultRow.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Results;

using Halterodata_POC.Common.DTOs;

/// <summary>
/// A result flattened with its athlete and competition, read once and then aggregated in memory.
/// </summary>
public sealed class ResultRow
{
    /// <summary>
    /// Gets the athlete identifier.
    /// </summary>
    public required int AthleteId { get; init; }

    /// <summary>
    /// Gets the licence number of the athlete.
    /// </summary>
    public required int LicenceId { get; init; }

    /// <summary>
    /// Gets the full name of the athlete.
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Gets the birth year of the athlete.
    /// </summary>
    public int? BirthYear { get; init; }

    /// <summary>
    /// Gets the country code of the athlete.
    /// </summary>
    public required string CountryCode { get; init; }

    /// <summary>
    /// Gets the club of the result.
    /// </summary>
    public string? Club { get; init; }

    /// <summary>
    /// Gets the category of the result.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Gets the series of the result.
    /// </summary>
    public string? Serie { get; init; }

    /// <summary>
    /// Gets the body weight, <c>null</c> when the athlete did not weigh in.
    /// </summary>
    public decimal? BodyWeight { get; init; }

    /// <summary>
    /// Gets the first snatch attempt.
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
    /// Gets the best snatch.
    /// </summary>
    public int? BestSnatch { get; init; }

    /// <summary>
    /// Gets the first clean and jerk attempt.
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
    /// Gets the best clean and jerk.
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
    /// Gets the season of the competition.
    /// </summary>
    public int? SeasonId { get; init; }

    /// <summary>
    /// Builds the identity of the athlete of this result.
    /// </summary>
    /// <returns>The identity.</returns>
    public AthleteSummaryDto ToAthlete()
    {
        return new AthleteSummaryDto
        {
            Id = this.AthleteId,
            LicenceId = this.LicenceId,
            FullName = this.FullName,
            BirthYear = this.BirthYear,
            CountryCode = this.CountryCode,
        };
    }
}
