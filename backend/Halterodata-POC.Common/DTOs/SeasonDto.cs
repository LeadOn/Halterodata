// <copyright file="SeasonDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A season, named as in Scoresheet.
/// </summary>
public sealed record SeasonDto
{
    /// <summary>
    /// Gets the database identifier.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public required string Name { get; init; }
}
