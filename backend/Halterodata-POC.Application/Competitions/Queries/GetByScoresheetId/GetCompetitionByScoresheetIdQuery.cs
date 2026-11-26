// <copyright file="GetCompetitionByScoresheetIdQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetByScoresheetId;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one competition, by its Scoresheet identifier, with all its results.
/// </summary>
public sealed record GetCompetitionByScoresheetIdQuery : IRequest<CompetitionDetailedDto?>
{
    /// <summary>
    /// Gets the Scoresheet identifier.
    /// </summary>
    public required int ScoresheetId { get; init; }
}
