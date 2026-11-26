// <copyright file="GetAthleteResultsQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetResults;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests every result of an athlete, newest first.
/// </summary>
public sealed record GetAthleteResultsQuery : IRequest<IReadOnlyList<AthleteResultDto>?>
{
    /// <summary>
    /// Gets the athlete identifier.
    /// </summary>
    public required int AthleteId { get; init; }
}
