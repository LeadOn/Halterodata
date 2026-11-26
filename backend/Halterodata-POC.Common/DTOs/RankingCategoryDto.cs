// <copyright file="RankingCategoryDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// The ranking of one weight class.
/// </summary>
public sealed record RankingCategoryDto
{
    /// <summary>
    /// Gets the weight class, as written by Scoresheet (<c>85</c>, <c>&gt;110</c>).
    /// </summary>
    public required string Weight { get; init; }

    /// <summary>
    /// Gets the number of athletes ranked.
    /// </summary>
    public required int Count { get; init; }

    /// <summary>
    /// Gets the first lines of the ranking.
    /// </summary>
    public required IReadOnlyList<RankingRowDto> Rows { get; init; }
}
