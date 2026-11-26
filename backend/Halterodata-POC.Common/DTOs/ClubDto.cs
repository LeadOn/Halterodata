// <copyright file="ClubDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A club over one season: its athletes, ranked by IWF points, and its competitions.
/// </summary>
public sealed record ClubDto
{
    /// <summary>
    /// Gets the name, as written by Scoresheet.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the season shown, or <c>null</c> when the club has no result linked to a season (every result is then shown).
    /// </summary>
    public required SeasonDto? Season { get; init; }

    /// <summary>
    /// Gets the seasons in which the club has results, newest first.
    /// </summary>
    public required IReadOnlyList<SeasonDto> Seasons { get; init; }

    /// <summary>
    /// Gets the athletes, best IWF points first.
    /// </summary>
    public required IReadOnlyList<ClubAthleteDto> Athletes { get; init; }

    /// <summary>
    /// Gets the competitions of the season, newest first.
    /// </summary>
    public required IReadOnlyList<ClubCompetitionDto> Competitions { get; init; }
}
