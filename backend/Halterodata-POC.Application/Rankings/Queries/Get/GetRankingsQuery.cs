// <copyright file="GetRankingsQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Rankings.Queries.Get;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests the rankings of a season, one per weight class.
/// </summary>
public sealed record GetRankingsQuery : IRequest<RankingDto>
{
    /// <summary>
    /// Gets the season ranked, or <c>null</c> for the current season.
    /// </summary>
    public int? SeasonId { get; init; }

    /// <summary>
    /// Gets the sex ranked, <c>M</c> or <c>F</c>.
    /// </summary>
    public required string Sex { get; init; }

    /// <summary>
    /// Gets the age group ranked, as written by Scoresheet.
    /// </summary>
    public required string AgeGroup { get; init; }

    /// <summary>
    /// Gets the value ranked.
    /// </summary>
    public required RankingSort SortBy { get; init; }

    /// <summary>
    /// Gets the number of lines kept per weight class.
    /// </summary>
    public required int Top { get; init; }

    /// <summary>
    /// Gets the only weight class returned, or <c>null</c> for all of them.
    /// </summary>
    public string? Weight { get; init; }
}
