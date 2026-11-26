// <copyright file="PageRequest.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Pagination parameters of a list. Out-of-range values are refused with a 400 before reaching the database.
/// </summary>
public class PageRequest
{
    /// <summary>
    /// Largest page size accepted.
    /// </summary>
    public const int MaxPageSize = 100;

    /// <summary>
    /// Largest page number accepted; with <see cref="MaxPageSize"/>, the offset stays far below <see cref="int.MaxValue"/>.
    /// </summary>
    public const int MaxPage = 100_000;

    /// <summary>
    /// Gets or sets the page number, starting at 1.
    /// </summary>
    [FromQuery(Name = "page")]
    [Range(1, MaxPage)]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    [FromQuery(Name = "size")]
    [Range(1, MaxPageSize)]
    public int Size { get; set; } = 10;
}
