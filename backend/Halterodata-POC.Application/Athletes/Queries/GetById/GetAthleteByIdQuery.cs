// <copyright file="GetAthleteByIdQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetById;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests one athlete with their current club and performances.
/// </summary>
public sealed record GetAthleteByIdQuery : IRequest<AthleteDto?>
{
    /// <summary>
    /// Gets the athlete identifier.
    /// </summary>
    public required int Id { get; init; }
}
