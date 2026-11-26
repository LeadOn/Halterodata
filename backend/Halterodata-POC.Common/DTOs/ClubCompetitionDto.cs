// <copyright file="ClubCompetitionDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A competition a club took part in.
/// </summary>
public sealed record ClubCompetitionDto
{
    /// <summary>
    /// Gets the competition identifier.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Gets the competition name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the competition date.
    /// </summary>
    public required DateTime Date { get; init; }

    /// <summary>
    /// Gets the number of athletes of the club in the competition.
    /// </summary>
    public required int Athletes { get; init; }
}
