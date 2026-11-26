// <copyright file="ImportJob.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

using Halterodata_POC.Application.Imports;
using Halterodata_POC.Common.DTOs;

/// <summary>
/// Status of an import job.
/// </summary>
public enum ImportJobStatus
{
    /// <summary>
    /// Waiting for the background service.
    /// </summary>
    Queued,

    /// <summary>
    /// Running.
    /// </summary>
    Running,

    /// <summary>
    /// Ended normally; failures of single pages are listed in the report.
    /// </summary>
    Succeeded,

    /// <summary>
    /// Stopped by an error or by the API shutting down.
    /// </summary>
    Failed,
}

/// <summary>
/// What an import job does.
/// </summary>
public enum ImportJobKind
{
    /// <summary>
    /// Imports the seasons asked for by hand.
    /// </summary>
    Import,

    /// <summary>
    /// Daily synchronisation: discovers the seasons and computes where each one starts.
    /// </summary>
    Sync,
}

/// <summary>
/// A Scoresheet import, run in the background. Its state is only kept in memory.
/// </summary>
public sealed class ImportJob
{
    private readonly Lock gate = new();
    private ImportJobStatus status = ImportJobStatus.Queued;
    private DateTimeOffset? startedOn;
    private DateTimeOffset? finishedOn;
    private string? error;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportJob"/> class.
    /// </summary>
    /// <param name="seasons">Scoresheet seasons to import.</param>
    /// <param name="after">Scoresheet identifier after which results are read.</param>
    /// <param name="requestedOn">When the import was requested.</param>
    public ImportJob(IReadOnlyList<int> seasons, int after, DateTimeOffset requestedOn)
        : this(ImportJobKind.Import, seasons, after, requestedOn)
    {
    }

    private ImportJob(ImportJobKind kind, IReadOnlyList<int> seasons, int after, DateTimeOffset requestedOn)
    {
        this.Kind = kind;
        this.Seasons = seasons;
        this.After = after;
        this.RequestedOn = requestedOn;
    }

    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Gets what the job does.
    /// </summary>
    public ImportJobKind Kind { get; }

    /// <summary>
    /// Gets the Scoresheet seasons to import; empty for a synchronisation, which chooses them itself.
    /// </summary>
    public IReadOnlyList<int> Seasons { get; }

    /// <summary>
    /// Gets the Scoresheet identifier after which results are read.
    /// </summary>
    public int After { get; }

    /// <summary>
    /// Gets when the import was requested.
    /// </summary>
    public DateTimeOffset RequestedOn { get; }

    /// <summary>
    /// Gets the report the import fills.
    /// </summary>
    public ImportReport Report { get; } = new();

    /// <summary>
    /// Gets a value indicating whether the job has not ended yet.
    /// </summary>
    public bool IsActive
    {
        get
        {
            lock (this.gate)
            {
                return this.status is ImportJobStatus.Queued or ImportJobStatus.Running;
            }
        }
    }

    /// <summary>
    /// Creates a synchronisation job.
    /// </summary>
    /// <param name="requestedOn">When it was requested.</param>
    /// <returns>The job.</returns>
    public static ImportJob ForSync(DateTimeOffset requestedOn) => new(ImportJobKind.Sync, [], 0, requestedOn);

    /// <summary>
    /// Marks the job as running.
    /// </summary>
    /// <param name="now">Current time.</param>
    public void Start(DateTimeOffset now) => this.Update(() => (this.status, this.startedOn) = (ImportJobStatus.Running, now));

    /// <summary>
    /// Marks the job as ended normally.
    /// </summary>
    /// <param name="now">Current time.</param>
    public void Succeed(DateTimeOffset now) => this.Update(() => (this.status, this.finishedOn) = (ImportJobStatus.Succeeded, now));

    /// <summary>
    /// Marks the job as failed.
    /// </summary>
    /// <param name="now">Current time.</param>
    /// <param name="reason">Why it stopped.</param>
    public void Fail(DateTimeOffset now, string reason) =>
        this.Update(() => (this.status, this.finishedOn, this.error) = (ImportJobStatus.Failed, now, reason));

    /// <summary>
    /// Copies the current state.
    /// </summary>
    /// <returns>The job as it stands.</returns>
    public ImportJobDto ToDto()
    {
        lock (this.gate)
        {
            return new ImportJobDto
            {
                Id = this.Id,
                Kind = this.Kind.ToString(),
                Status = this.status.ToString(),
                Seasons = this.Seasons,
                After = this.After,
                RequestedOn = this.RequestedOn,
                StartedOn = this.startedOn,
                FinishedOn = this.finishedOn,
                Error = this.error,
                Report = this.Report.ToDto(),
            };
        }
    }

    private void Update(Action change)
    {
        lock (this.gate)
        {
            change();
        }
    }
}
