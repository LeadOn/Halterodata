// <copyright file="SyncCompetitionsCommand.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.SyncCompetitions;

using MediatR;

/// <summary>
/// Daily synchronisation with Scoresheet: discovers the seasons, then imports, for the current season and every
/// season with a recent open competition, the competitions from the oldest still open one onward.
/// </summary>
public sealed record SyncCompetitionsCommand : IRequest
{
    /// <summary>
    /// Number of days after which an open competition is considered forgotten: it no longer holds back the start.
    /// </summary>
    public const int StaleAfterDays = 30;

    /// <summary>
    /// Gets the report the synchronisation fills as it goes.
    /// </summary>
    public required ImportReport Report { get; init; }
}
