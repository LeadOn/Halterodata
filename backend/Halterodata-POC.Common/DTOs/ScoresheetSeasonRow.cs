// <copyright file="ScoresheetSeasonRow.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A season as listed on the Scoresheet home page, values not yet interpreted.
/// </summary>
public sealed record ScoresheetSeasonRow
{
    /// <summary>
    /// Gets the Scoresheet identifier, suffix of the season's radio button (<c>season_10</c>).
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the name (<c>Saison 2026/2027</c>).
    /// </summary>
    public required string Name { get; init; }
}
