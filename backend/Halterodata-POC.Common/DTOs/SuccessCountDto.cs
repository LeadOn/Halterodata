// <copyright file="SuccessCountDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// Attempts made and attempted, per lift. An attempt not taken counts in neither.
/// </summary>
public sealed record SuccessCountDto
{
    /// <summary>
    /// Gets the number of snatch attempts made.
    /// </summary>
    public int SnatchMade { get; init; }

    /// <summary>
    /// Gets the number of snatch attempts taken, made or missed.
    /// </summary>
    public int SnatchAttempted { get; init; }

    /// <summary>
    /// Gets the number of clean and jerk attempts made.
    /// </summary>
    public int CjMade { get; init; }

    /// <summary>
    /// Gets the number of clean and jerk attempts taken, made or missed.
    /// </summary>
    public int CjAttempted { get; init; }
}
