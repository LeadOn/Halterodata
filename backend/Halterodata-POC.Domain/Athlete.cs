// <copyright file="Athlete.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Domain;

/// <summary>
/// A weightlifter, identified by their federation licence.
/// </summary>
public sealed class Athlete
{
    /// <summary>
    /// Gets or sets the database identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the federation licence number, unique per athlete.
    /// </summary>
    public int LicenceId { get; set; }

    /// <summary>
    /// Gets or sets the full name, first names then last names.
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Gets or sets the birth year, or <c>null</c> when unknown. Scoresheet only gives the year.
    /// </summary>
    public int? BirthYear { get; set; }

    /// <summary>
    /// Gets or sets the country code, as given by Scoresheet (e.g. <c>FRA</c>).
    /// </summary>
    public required string CountryCode { get; set; }

    /// <summary>
    /// Gets or sets the athlete's results.
    /// </summary>
    public List<CompetitionDetail> CompetitionDetails { get; set; } = [];
}
