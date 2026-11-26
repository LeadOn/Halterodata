// <copyright file="ScoresheetCompetitionRow.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// One competition as listed on a Scoresheet season page. Values are the page's text, unparsed.
/// </summary>
public sealed record ScoresheetCompetitionRow
{
    /// <summary>
    /// Gets the Scoresheet identifier, last segment of the competition link.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the league.
    /// </summary>
    public required string League { get; init; }

    /// <summary>
    /// Gets the gender (<c>Masculin</c>, <c>Feminin</c>, <c>Mixte</c>).
    /// </summary>
    public required string Gender { get; init; }

    /// <summary>
    /// Gets the type (<c>Equipes</c> or <c>Individuel</c>).
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Gets the date, in French (<c>Sam. 12 Oct 2024</c>).
    /// </summary>
    public required string Date { get; init; }

    /// <summary>
    /// Gets the state (<c>Close</c> once results are final).
    /// </summary>
    public required string State { get; init; }
}
