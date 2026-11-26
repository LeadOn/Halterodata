// <copyright file="SearchPageRequest.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Pagination and keyword search parameters of a list.
/// </summary>
public sealed class SearchPageRequest : PageRequest
{
    /// <summary>
    /// Longest keywords accepted.
    /// </summary>
    public const int MaxKeywordsLength = 100;

    /// <summary>
    /// Gets or sets the keywords: searched in the name and league of competitions, the name of clubs, or the name
    /// and licence of athletes, depending on the list.
    /// </summary>
    [FromQuery(Name = "keywords")]
    [StringLength(MaxKeywordsLength)]
    public string? Keywords { get; set; }
}
