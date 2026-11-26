// <copyright file="ClubRequest.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Parameters of a club page.
/// </summary>
public sealed class ClubRequest
{
    /// <summary>
    /// Longest club name accepted.
    /// </summary>
    public const int MaxNameLength = 200;

    /// <summary>
    /// Gets or sets the club name, as written by Scoresheet.
    /// </summary>
    [FromQuery(Name = "name")]
    [Required]
    [StringLength(MaxNameLength, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the season shown; the latest season of the club when absent.
    /// </summary>
    [FromQuery(Name = "season")]
    [Range(1, int.MaxValue)]
    public int? Season { get; set; }
}
