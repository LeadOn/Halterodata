// <copyright file="ImportJobs.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

using System.Threading.Channels;

/// <summary>
/// Import jobs of this API instance: one runs at a time, the most recent ones stay readable. Kept in memory, so
/// they are lost when the API restarts.
/// </summary>
public sealed class ImportJobs
{
    private const int KeptJobs = 20;

    private readonly Lock gate = new();
    private readonly LinkedList<ImportJob> recent = new();
    private readonly Channel<ImportJob> queue = Channel.CreateUnbounded<ImportJob>(new UnboundedChannelOptions { SingleReader = true });

    /// <summary>
    /// Gets the jobs waiting for the background service.
    /// </summary>
    public ChannelReader<ImportJob> Queue => this.queue.Reader;

    /// <summary>
    /// Queues a job, unless another one has not ended yet.
    /// </summary>
    /// <param name="job">The job.</param>
    /// <returns><c>false</c> when another job is queued or running.</returns>
    public bool TryEnqueue(ImportJob job)
    {
        lock (this.gate)
        {
            if (this.recent.Any(x => x.IsActive))
            {
                return false;
            }

            this.recent.AddFirst(job);
            if (this.recent.Count > KeptJobs)
            {
                this.recent.RemoveLast();
            }

            return this.queue.Writer.TryWrite(job);
        }
    }

    /// <summary>
    /// Finds a recent job.
    /// </summary>
    /// <param name="id">Its identifier.</param>
    /// <returns>The job, or <c>null</c> when unknown or too old.</returns>
    public ImportJob? Find(Guid id)
    {
        lock (this.gate)
        {
            return this.recent.FirstOrDefault(x => x.Id == id);
        }
    }
}
