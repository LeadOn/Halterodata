// <copyright file="AthleteListItemDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// An athlete as listed by a search, with the club of their most recent result.
/// </summary>
public sealed record AthleteListItemDto : AthleteSummaryDto
{
    /// <summary>
    /// Gets the club of the athlete's most recent result, or <c>null</c> without any result.
    /// </summary>
    public string? CurrentClub { get; init; }
}
