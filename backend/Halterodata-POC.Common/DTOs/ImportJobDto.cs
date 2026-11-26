// <copyright file="ImportJobDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A Scoresheet import requested through the admin route.
/// </summary>
public sealed record ImportJobDto
{
    /// <summary>
    /// Gets the identifier, to read the job's status.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets what the job does: <c>Import</c> (seasons asked for by hand) or <c>Sync</c> (daily synchronisation).
    /// </summary>
    public required string Kind { get; init; }

    /// <summary>
    /// Gets the status: <c>Queued</c>, <c>Running</c>, <c>Succeeded</c> or <c>Failed</c>.
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Gets the Scoresheet seasons imported.
    /// </summary>
    public required IReadOnlyList<int> Seasons { get; init; }

    /// <summary>
    /// Gets the Scoresheet identifier after which results are read.
    /// </summary>
    public required int After { get; init; }

    /// <summary>
    /// Gets when the import was requested.
    /// </summary>
    public required DateTimeOffset RequestedOn { get; init; }

    /// <summary>
    /// Gets when the import started.
    /// </summary>
    public DateTimeOffset? StartedOn { get; init; }

    /// <summary>
    /// Gets when the import ended.
    /// </summary>
    public DateTimeOffset? FinishedOn { get; init; }

    /// <summary>
    /// Gets why the import stopped, when it failed.
    /// </summary>
    public string? Error { get; init; }

    /// <summary>
    /// Gets the progress and outcome.
    /// </summary>
    public required ImportReportDto Report { get; init; }
}
