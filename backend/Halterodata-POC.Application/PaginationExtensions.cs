// <copyright file="PaginationExtensions.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application;

using Halterodata_POC.Common.DTOs;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Pagination of EF Core queries.
/// </summary>
public static class PaginationExtensions
{
    /// <summary>
    /// Counts the query, then reads one page of it.
    /// </summary>
    /// <typeparam name="T">Type of the items.</typeparam>
    /// <param name="orderedQuery">
    /// The query, already sorted on a unique key: without a total order, the database may return an item on two pages.
    /// </param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Page size, at least 1.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page and the total count.</returns>
    public static async Task<ListResultDto<T>> ToPageAsync<T>(
        this IQueryable<T> orderedQuery,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var total = await orderedQuery.CountAsync(cancellationToken);
        var results = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new ListResultDto<T>
        {
            Page = page,
            ResultsPerPage = pageSize,
            Total = total,
            Results = results,
        };
    }
}
