// <copyright file="ImportReportDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// Progress and outcome of a Scoresheet import, at the time it was read.
/// </summary>
public sealed record ImportReportDto
{
    /// <summary>
    /// Gets the number of seasons discovered on Scoresheet and created (synchronisation only).
    /// </summary>
    public int SeasonsCreated { get; init; }

    /// <summary>
    /// Gets the number of competitions created.
    /// </summary>
    public required int CompetitionsCreated { get; init; }

    /// <summary>
    /// Gets the number of competitions updated.
    /// </summary>
    public required int CompetitionsUpdated { get; init; }

    /// <summary>
    /// Gets the number of closed competitions whose results are to be read.
    /// </summary>
    public required int CompetitionsToRead { get; init; }

    /// <summary>
    /// Gets the number of competitions whose results were read, successfully or not.
    /// </summary>
    public required int CompetitionsRead { get; init; }

    /// <summary>
    /// Gets the number of athletes created.
    /// </summary>
    public required int AthletesCreated { get; init; }

    /// <summary>
    /// Gets the number of results created.
    /// </summary>
    public required int ResultsCreated { get; init; }

    /// <summary>
    /// Gets the number of results updated.
    /// </summary>
    public required int ResultsUpdated { get; init; }

    /// <summary>
    /// Gets the pages that could not be read (a season or a competition): nothing was written for them.
    /// </summary>
    public required IReadOnlyList<string> Failures { get; init; }

    /// <summary>
    /// Gets the lines that were not imported, with their reason.
    /// </summary>
    public required IReadOnlyList<string> Rejections { get; init; }

    /// <summary>
    /// Gets the lines imported with a fallback value.
    /// </summary>
    public required IReadOnlyList<string> Warnings { get; init; }

    /// <summary>
    /// Gets the steps of a synchronisation, such as where each season starts.
    /// </summary>
    public IReadOnlyList<string> Steps { get; init; } = [];
}
