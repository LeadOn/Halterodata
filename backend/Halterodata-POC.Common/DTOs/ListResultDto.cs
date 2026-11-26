// <copyright file="ListResultDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// One page of a paginated list.
/// </summary>
/// <typeparam name="T">Type of the items.</typeparam>
public sealed record ListResultDto<T>
{
    /// <summary>
    /// Gets the page number, starting at 1.
    /// </summary>
    public required int Page { get; init; }

    /// <summary>
    /// Gets the requested page size.
    /// </summary>
    public required int ResultsPerPage { get; init; }

    /// <summary>
    /// Gets the number of items across all pages.
    /// </summary>
    public required int Total { get; init; }

    /// <summary>
    /// Gets the items of the page.
    /// </summary>
    public required IReadOnlyList<T> Results { get; init; }
}
