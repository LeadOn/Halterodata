// <copyright file="ClubSummaryDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A club, as listed.
/// </summary>
public sealed record ClubSummaryDto
{
    /// <summary>
    /// Gets the name, as written by Scoresheet. It identifies the club.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the number of athletes who lifted for the club.
    /// </summary>
    public required int Athletes { get; init; }

    /// <summary>
    /// Gets the number of results of the club.
    /// </summary>
    public required int Results { get; init; }
}
