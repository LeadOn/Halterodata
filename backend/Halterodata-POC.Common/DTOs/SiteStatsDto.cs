// <copyright file="SiteStatsDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// Figures about the whole database.
/// </summary>
public sealed record SiteStatsDto
{
    /// <summary>
    /// Gets the number of competitions.
    /// </summary>
    public required int Competitions { get; init; }

    /// <summary>
    /// Gets the number of athletes.
    /// </summary>
    public required int Athletes { get; init; }

    /// <summary>
    /// Gets the number of clubs.
    /// </summary>
    public required int Clubs { get; init; }

    /// <summary>
    /// Gets the number of results.
    /// </summary>
    public required int Results { get; init; }

    /// <summary>
    /// Gets the current season: the one of the most recent competition.
    /// </summary>
    public required SeasonDto? Season { get; init; }

    /// <summary>
    /// Gets the number of competitions per season, oldest first.
    /// </summary>
    public required IReadOnlyList<SeasonCountDto> CompetitionsPerSeason { get; init; }

    /// <summary>
    /// Gets the attempts made and attempted over the current season.
    /// </summary>
    public required SuccessCountDto SeasonSuccess { get; init; }

    /// <summary>
    /// Gets the best clubs of the current season.
    /// </summary>
    public required IReadOnlyList<ClubScoreDto> TopClubs { get; init; }
}
