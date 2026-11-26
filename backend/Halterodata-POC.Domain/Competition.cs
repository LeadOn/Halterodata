// <copyright file="Competition.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Domain;

/// <summary>
/// State of a competition on Scoresheet.
/// </summary>
public enum CompetitionState
{
    /// <summary>
    /// Competition still open: results may change.
    /// </summary>
    Open = 0,

    /// <summary>
    /// Competition closed: results are final.
    /// </summary>
    Closed = 1,
}

/// <summary>
/// Gender of the athletes of a competition.
/// </summary>
public enum CompetitionGender
{
    /// <summary>
    /// Men only.
    /// </summary>
    Male = 0,

    /// <summary>
    /// Women only.
    /// </summary>
    Female = 1,

    /// <summary>
    /// Men and women.
    /// </summary>
    Mixed = 2,
}

/// <summary>
/// A competition imported from Scoresheet.
/// </summary>
public sealed class Competition
{
    /// <summary>
    /// Gets or sets the database identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the Scoresheet identifier, unique per competition.
    /// </summary>
    public int ScoresheetId { get; set; }

    /// <summary>
    /// Gets or sets the season identifier, when the season is known.
    /// </summary>
    public int? SeasonId { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the gender of the athletes.
    /// </summary>
    public CompetitionGender Gender { get; set; }

    /// <summary>
    /// Gets or sets the league that organises it.
    /// </summary>
    public required string League { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether it is a team competition (<c>false</c> for individual).
    /// </summary>
    public bool Type { get; set; }

    /// <summary>
    /// Gets or sets the date.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets or sets the state.
    /// </summary>
    public CompetitionState State { get; set; }

    /// <summary>
    /// Gets or sets the results.
    /// </summary>
    public List<CompetitionDetail> Details { get; set; } = [];

    /// <summary>
    /// Gets or sets the season, when known.
    /// </summary>
    public Season? Season { get; set; }
}
