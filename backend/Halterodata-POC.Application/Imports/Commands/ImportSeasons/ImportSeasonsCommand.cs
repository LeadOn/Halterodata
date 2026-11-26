// <copyright file="ImportSeasonsCommand.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.ImportSeasons;

using MediatR;

/// <summary>
/// Imports seasons from Scoresheet: their competitions, then the results of the closed ones.
/// </summary>
public sealed record ImportSeasonsCommand : IRequest
{
    /// <summary>
    /// Gets the Scoresheet season identifiers.
    /// </summary>
    public required IReadOnlyList<int> Seasons { get; init; }

    /// <summary>
    /// Gets the Scoresheet identifier after which results are read: closed competitions with a lower or equal
    /// identifier keep the results already in the database. 0 reads them all.
    /// </summary>
    public int After { get; init; }

    /// <summary>
    /// Gets the report the import fills as it goes.
    /// </summary>
    public required ImportReport Report { get; init; }
}
