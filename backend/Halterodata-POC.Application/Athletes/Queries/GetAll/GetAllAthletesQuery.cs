// <copyright file="GetAllAthletesQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetAll;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one page of athletes, sorted by name, optionally filtered by keywords.
/// </summary>
public sealed record GetAllAthletesQuery : IRequest<ListResultDto<AthleteListItemDto>>
{
    /// <summary>
    /// Gets the page number, starting at 1.
    /// </summary>
    public required int Page { get; init; }

    /// <summary>
    /// Gets the page size.
    /// </summary>
    public required int PageSize { get; init; }

    /// <summary>
    /// Gets the keywords: every word must appear in the name, in any order, or the whole is a licence number.
    /// </summary>
    public string? Keywords { get; init; }
}
