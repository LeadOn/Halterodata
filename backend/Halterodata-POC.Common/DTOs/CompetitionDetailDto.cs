// <copyright file="CompetitionDetailDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// The result of one athlete in a competition. A negative attempt is a missed lift.
/// </summary>
public sealed record CompetitionDetailDto
{
    /// <summary>
    /// Gets the club the athlete competed for.
    /// </summary>
    public string? Club { get; init; }

    /// <summary>
    /// Gets the country code the athlete competed for.
    /// </summary>
    public string? CountryCode { get; init; }

    /// <summary>
    /// Gets the body weight, in kilograms.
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
    /// Gets the series.
    /// </summary>
    public string? Serie { get; init; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Gets the IWF points.
    /// </summary>
    public decimal? Iwf { get; init; }

    /// <summary>
    /// Gets the athlete.
    /// </summary>
    public required AthleteSummaryDto Athlete { get; init; }
}
