// <copyright file="GetCompetitionsByAthleteIdQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetByAthleteId;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one page of the competitions of an athlete, newest first, optionally filtered by keywords.
/// </summary>
public sealed record GetCompetitionsByAthleteIdQuery : IRequest<ListResultDto<CompetitionDto>?>
{
    /// <summary>
    /// Gets the athlete identifier.
    /// </summary>
    public required int AthleteId { get; init; }

    /// <summary>
    /// Gets the page number, starting at 1.
    /// </summary>
    public required int Page { get; init; }

    /// <summary>
    /// Gets the page size.
    /// </summary>
    public required int PageSize { get; init; }

    /// <summary>
    /// Gets the keywords searched in the name and the league.
    /// </summary>
    public string? Keywords { get; init; }
}
