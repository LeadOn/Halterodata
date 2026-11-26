// <copyright file="Season.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Domain;

/// <summary>
/// A Scoresheet season. Seasons are entered by hand: the importer only links competitions to existing ones.
/// </summary>
public sealed class Season
{
    /// <summary>
    /// Gets or sets the database identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the Scoresheet identifier, unique per season.
    /// </summary>
    public int ScoresheetId { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the competitions of the season.
    /// </summary>
    public List<Competition> Competitions { get; set; } = [];
}
