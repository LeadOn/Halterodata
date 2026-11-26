// <copyright file="CompetitionDetail.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Domain;

/// <summary>
/// The result of one athlete in one competition.
/// </summary>
/// <remarks>
/// A negative attempt is a missed lift; <c>null</c> means the value is unknown or the lift was not attempted.
/// </remarks>
public sealed class CompetitionDetail
{
    /// <summary>
    /// Gets or sets the database identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the competition identifier.
    /// </summary>
    public int CompetitionId { get; set; }

    /// <summary>
    /// Gets or sets the athlete identifier.
    /// </summary>
    public int AthleteId { get; set; }

    /// <summary>
    /// Gets or sets the club the athlete competed for.
    /// </summary>
    public string? Club { get; set; }

    /// <summary>
    /// Gets or sets the country code the athlete competed for.
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Gets or sets the body weight, in kilograms.
    /// </summary>
    public decimal? BodyWeight { get; set; }

    /// <summary>
    /// Gets or sets the first snatch attempt, in kilograms.
    /// </summary>
    public int? Snatch1 { get; set; }

    /// <summary>
    /// Gets or sets the second snatch attempt, in kilograms.
    /// </summary>
    public int? Snatch2 { get; set; }

    /// <summary>
    /// Gets or sets the third snatch attempt, in kilograms.
    /// </summary>
    public int? Snatch3 { get; set; }

    /// <summary>
    /// Gets or sets the best snatch, in kilograms.
    /// </summary>
    public int? BestSnatch { get; set; }

    /// <summary>
    /// Gets or sets the first clean and jerk attempt, in kilograms.
    /// </summary>
    public int? Cj1 { get; set; }

    /// <summary>
    /// Gets or sets the second clean and jerk attempt, in kilograms.
    /// </summary>
    public int? Cj2 { get; set; }

    /// <summary>
    /// Gets or sets the third clean and jerk attempt, in kilograms.
    /// </summary>
    public int? Cj3 { get; set; }

    /// <summary>
    /// Gets or sets the best clean and jerk, in kilograms.
    /// </summary>
    public int? BestCj { get; set; }

    /// <summary>
    /// Gets or sets the total, in kilograms.
    /// </summary>
    public int? Total { get; set; }

    /// <summary>
    /// Gets or sets the series (session) the athlete competed in.
    /// </summary>
    public string? Serie { get; set; }

    /// <summary>
    /// Gets or sets the category (age and body weight class).
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Gets or sets the IWF points.
    /// </summary>
    public decimal? Iwf { get; set; }

    /// <summary>
    /// Gets or sets the competition.
    /// </summary>
    public Competition Competition { get; set; } = null!;

    /// <summary>
    /// Gets or sets the athlete.
    /// </summary>
    public Athlete Athlete { get; set; } = null!;
}
