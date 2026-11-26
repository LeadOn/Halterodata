// <copyright file="SeasonCountDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// The number of competitions of a season.
/// </summary>
public sealed record SeasonCountDto
{
    /// <summary>
    /// Gets the season.
    /// </summary>
    public required SeasonDto Season { get; init; }

    /// <summary>
    /// Gets the number of competitions.
    /// </summary>
    public required int Competitions { get; init; }
}
