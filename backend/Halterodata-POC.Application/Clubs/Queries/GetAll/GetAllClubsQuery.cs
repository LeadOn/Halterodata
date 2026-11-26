// <copyright file="GetAllClubsQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Clubs.Queries.GetAll;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one page of clubs, sorted by name.
/// </summary>
public sealed record GetAllClubsQuery : IRequest<ListResultDto<ClubSummaryDto>>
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
    /// Gets the keywords searched in the club name, or <c>null</c> for every club.
    /// </summary>
    public string? Keywords { get; init; }
}
