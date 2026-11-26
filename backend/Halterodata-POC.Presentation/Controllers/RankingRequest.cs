// <copyright file="RankingRequest.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Parameters of the rankings.
/// </summary>
public sealed class RankingRequest
{
    /// <summary>
    /// Largest number of lines per weight class.
    /// </summary>
    public const int MaxTop = 100;

    /// <summary>
    /// Gets or sets the season ranked; the current season when absent.
    /// </summary>
    [FromQuery(Name = "season")]
    [Range(1, int.MaxValue)]
    public int? Season { get; set; }

    /// <summary>
    /// Gets or sets the sex ranked: <c>M</c> or <c>F</c>.
    /// </summary>
    [FromQuery(Name = "sex")]
    [RegularExpression("^[MF]$")]
    public string Sex { get; set; } = "M";

    /// <summary>
    /// Gets or sets the age group ranked, as written by Scoresheet (<c>SEN</c>, <c>U20</c>…).
    /// </summary>
    [FromQuery(Name = "ageGroup")]
    [RegularExpression("^[A-Z0-9]{1,5}$")]
    public string AgeGroup { get; set; } = "SEN";

    /// <summary>
    /// Gets or sets the value ranked: <c>total</c>, <c>iwf</c>, <c>snatch</c> or <c>cj</c>.
    /// </summary>
    [FromQuery(Name = "sortBy")]
    [RegularExpression("^(total|iwf|snatch|cj)$")]
    public string SortBy { get; set; } = "total";

    /// <summary>
    /// Gets or sets the number of lines per weight class.
    /// </summary>
    [FromQuery(Name = "top")]
    [Range(1, MaxTop)]
    public int Top { get; set; } = 5;

    /// <summary>
    /// Gets or sets the only weight class returned (<c>85</c>, <c>&gt;110</c>); every class when absent.
    /// </summary>
    [FromQuery(Name = "weight")]
    [RegularExpression(@"^[>+]?\d{1,3}$")]
    public string? Weight { get; set; }
}
