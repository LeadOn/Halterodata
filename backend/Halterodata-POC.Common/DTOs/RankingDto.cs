// <copyright file="RankingDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// The rankings of one season, sex and age group, one per weight class.
/// </summary>
public sealed record RankingDto
{
    /// <summary>
    /// Gets the season ranked, or <c>null</c> when there is none.
    /// </summary>
    public required SeasonDto? Season { get; init; }

    /// <summary>
    /// Gets the seasons that can be ranked, newest first.
    /// </summary>
    public required IReadOnlyList<SeasonDto> Seasons { get; init; }

    /// <summary>
    /// Gets the sex ranked, <c>M</c> or <c>F</c>.
    /// </summary>
    public required string Sex { get; init; }

    /// <summary>
    /// Gets the age group ranked, as written by Scoresheet (<c>SEN</c>, <c>U20</c>…).
    /// </summary>
    public required string AgeGroup { get; init; }

    /// <summary>
    /// Gets the value ranked: <c>total</c>, <c>iwf</c>, <c>snatch</c> or <c>cj</c>.
    /// </summary>
    public required string SortBy { get; init; }

    /// <summary>
    /// Gets the rankings, lightest weight class first.
    /// </summary>
    public required IReadOnlyList<RankingCategoryDto> Categories { get; init; }
}
