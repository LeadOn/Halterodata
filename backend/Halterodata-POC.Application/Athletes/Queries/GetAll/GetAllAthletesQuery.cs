// <copyright file="GetAllAthletesQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetAll;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one page of athletes, sorted by name.
/// </summary>
public sealed record GetAllAthletesQuery : IRequest<ListResultDto<AthleteSummaryDto>>
{
    /// <summary>
    /// Gets the page number, starting at 1.
    /// </summary>
    public required int Page { get; init; }

    /// <summary>
    /// Gets the page size.
    /// </summary>
    public required int PageSize { get; init; }
}
