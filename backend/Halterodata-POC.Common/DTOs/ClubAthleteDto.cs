// <copyright file="ClubAthleteDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// An athlete of a club, with their bests over the season shown.
/// </summary>
public sealed record ClubAthleteDto
{
    /// <summary>
    /// Gets the identity of the athlete.
    /// </summary>
    public required AthleteSummaryDto Athlete { get; init; }

    /// <summary>
    /// Gets the sex read from the categories, <c>M</c> or <c>F</c>, or <c>null</c> when unknown.
    /// </summary>
    public string? Sex { get; init; }

    /// <summary>
    /// Gets the category of the most recent result.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Gets the best snatch.
    /// </summary>
    public int? BestSnatch { get; init; }

    /// <summary>
    /// Gets the best clean and jerk.
    /// </summary>
    public int? BestCj { get; init; }

    /// <summary>
    /// Gets the best total.
    /// </summary>
    public int? BestTotal { get; init; }

    /// <summary>
    /// Gets the best IWF points.
    /// </summary>
    public decimal? BestIwf { get; init; }

    /// <summary>
    /// Gets the number of competitions.
    /// </summary>
    public required int Competitions { get; init; }

    /// <summary>
    /// Gets the attempts made and attempted.
    /// </summary>
    public required SuccessCountDto Success { get; init; }
}
