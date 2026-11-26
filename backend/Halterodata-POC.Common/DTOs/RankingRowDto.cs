// <copyright file="RankingRowDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// One line of a ranking: an athlete and their best performance.
/// </summary>
public sealed record RankingRowDto
{
    /// <summary>
    /// Gets the rank; equal values share it.
    /// </summary>
    public required int Rank { get; init; }

    /// <summary>
    /// Gets the identity of the athlete.
    /// </summary>
    public required AthleteSummaryDto Athlete { get; init; }

    /// <summary>
    /// Gets the club of the result.
    /// </summary>
    public string? Club { get; init; }

    /// <summary>
    /// Gets the value ranked: kilograms, or IWF points.
    /// </summary>
    public required decimal Value { get; init; }

    /// <summary>
    /// Gets the competition where the value was lifted.
    /// </summary>
    public required int CompetitionId { get; init; }
}
