// <copyright file="AthleteDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// An athlete with their current club and their last and best performances.
/// </summary>
public sealed record AthleteDto : AthleteSummaryDto
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AthleteDto"/> class.
    /// </summary>
    /// <param name="athlete">Identity of the athlete.</param>
    [SetsRequiredMembers]
    public AthleteDto(AthleteSummaryDto athlete)
        : base(athlete)
    {
    }

    /// <summary>
    /// Gets the club of the athlete's most recent result, or <c>null</c> without any result.
    /// </summary>
    public string? CurrentClub { get; init; }

    /// <summary>
    /// Gets the sex read from the categories of the results (<c>SEN M 85</c>), <c>M</c> or <c>F</c>, or <c>null</c>
    /// when no category says it.
    /// </summary>
    public string? Sex { get; init; }

    /// <summary>
    /// Gets the most recent weighed-in performance. Every field is <c>null</c> without any result.
    /// </summary>
    public StatRecapDto LastStats { get; init; } = new();

    /// <summary>
    /// Gets the best snatch, clean and jerk, total and IWF points, each taken separately.
    /// Every field is <c>null</c> without any result.
    /// </summary>
    public StatRecapDto BestStats { get; init; } = new();
}
