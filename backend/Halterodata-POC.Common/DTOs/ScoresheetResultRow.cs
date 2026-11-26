// <copyright file="ScoresheetResultRow.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// One athlete's line on a Scoresheet competition page. Values are the page's text, unparsed: numbers are in the
/// French format (<c>72,50</c>), a missed attempt is negative.
/// </summary>
public sealed record ScoresheetResultRow
{
    /// <summary>
    /// Gets the licence number.
    /// </summary>
    public required string Licence { get; init; }

    /// <summary>
    /// Gets the name, last names in capitals first (<c>DUPONT Jean</c>).
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the birth year (column "AN").
    /// </summary>
    public required string BirthYear { get; init; }

    /// <summary>
    /// Gets the club.
    /// </summary>
    public required string Club { get; init; }

    /// <summary>
    /// Gets the nation.
    /// </summary>
    public required string Nation { get; init; }

    /// <summary>
    /// Gets the body weight.
    /// </summary>
    public required string BodyWeight { get; init; }

    /// <summary>
    /// Gets the three snatch attempts.
    /// </summary>
    public required IReadOnlyList<string> Snatches { get; init; }

    /// <summary>
    /// Gets the best snatch.
    /// </summary>
    public required string BestSnatch { get; init; }

    /// <summary>
    /// Gets the three clean and jerk attempts.
    /// </summary>
    public required IReadOnlyList<string> CleanAndJerks { get; init; }

    /// <summary>
    /// Gets the best clean and jerk.
    /// </summary>
    public required string BestCleanAndJerk { get; init; }

    /// <summary>
    /// Gets the total.
    /// </summary>
    public required string Total { get; init; }

    /// <summary>
    /// Gets the series.
    /// </summary>
    public required string Serie { get; init; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public required string Category { get; init; }

    /// <summary>
    /// Gets the IWF points.
    /// </summary>
    public required string Iwf { get; init; }
}
