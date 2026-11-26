// <copyright file="GetClubByNameQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Clubs.Queries.GetByName;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests a club over one season.
/// </summary>
public sealed record GetClubByNameQuery : IRequest<ClubDto?>
{
    /// <summary>
    /// Gets the club name, as written by Scoresheet.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the season shown, or <c>null</c> for the latest season of the club.
    /// </summary>
    public int? SeasonId { get; init; }
}
