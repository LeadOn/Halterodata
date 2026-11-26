// <copyright file="GetCompetitionByIdQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetById;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one competition with all its results.
/// </summary>
public sealed record GetCompetitionByIdQuery : IRequest<CompetitionDetailedDto?>
{
    /// <summary>
    /// Gets the competition identifier.
    /// </summary>
    public required int Id { get; init; }
}
