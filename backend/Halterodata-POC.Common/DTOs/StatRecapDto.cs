// <copyright file="StatRecapDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A set of performances of an athlete.
/// </summary>
public sealed record StatRecapDto
{
    /// <summary>
    /// Gets the snatch, in kilograms.
    /// </summary>
    public int? Snatch { get; init; }

    /// <summary>
    /// Gets the clean and jerk, in kilograms.
    /// </summary>
    public int? Cj { get; init; }

    /// <summary>
    /// Gets the total, in kilograms.
    /// </summary>
    public int? Total { get; init; }

    /// <summary>
    /// Gets the IWF points.
    /// </summary>
    public decimal? Iwf { get; init; }

    /// <summary>
    /// Gets the body weight, in kilograms.
    /// </summary>
    public decimal? BodyWeight { get; init; }

    /// <summary>
    /// Gets the series.
    /// </summary>
    public string? Serie { get; init; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public string? Category { get; init; }
}
