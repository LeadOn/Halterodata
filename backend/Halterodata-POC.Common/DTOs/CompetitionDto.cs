// <copyright file="CompetitionDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

using Halterodata_POC.Domain;

/// <summary>
/// A competition, as listed.
/// </summary>
public record CompetitionDto
{
    /// <summary>
    /// Gets the database identifier.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Gets the Scoresheet identifier.
    /// </summary>
    public required int ScoresheetId { get; init; }

    /// <summary>
    /// Gets the season identifier, when known.
    /// </summary>
    public required int? SeasonId { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the gender of the athletes (0 male, 1 female, 2 mixed).
    /// </summary>
    public required CompetitionGender Gender { get; init; }

    /// <summary>
    /// Gets the league.
    /// </summary>
    public required string League { get; init; }

    /// <summary>
    /// Gets a value indicating whether it is a team competition.
    /// </summary>
    public required bool Type { get; init; }

    /// <summary>
    /// Gets the date.
    /// </summary>
    public required DateTime Date { get; init; }

    /// <summary>
    /// Gets the state (0 open, 1 closed).
    /// </summary>
    public required CompetitionState State { get; init; }
}
