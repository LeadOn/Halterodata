// <copyright file="DailySyncService.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

using Microsoft.Extensions.Options;

/// <summary>
/// Queues the Scoresheet synchronisation every day, when enabled. It goes through the import queue, so it never
/// runs at the same time as an import started by hand.
/// </summary>
public sealed class DailySyncService : BackgroundService
{
    /// <summary>
    /// Wait before trying again when another import is still running.
    /// </summary>
    private static readonly TimeSpan BusyRetry = TimeSpan.FromMinutes(10);

    private readonly ImportJobs jobs;
    private readonly SyncOptions options;
    private readonly TimeProvider clock;
    private readonly ILogger<DailySyncService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DailySyncService"/> class.
    /// </summary>
    /// <param name="jobs">The import jobs.</param>
    /// <param name="options">Synchronisation settings.</param>
    /// <param name="clock">Clock.</param>
    /// <param name="logger">Logger.</param>
    public DailySyncService(ImportJobs jobs, IOptions<SyncOptions> options, TimeProvider clock, ILogger<DailySyncService> logger)
    {
        this.jobs = jobs;
        this.options = options.Value;
        this.clock = clock;
        this.logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!this.options.Enabled)
        {
            this.logger.LogInformation("Daily Scoresheet synchronisation disabled (Sync:Enabled)");
            return;
        }

        var zone = this.FindZone();
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var next = DailySchedule.NextRun(this.clock.GetUtcNow(), this.options.DailyAt, zone);
                this.logger.LogInformation("Next Scoresheet synchronisation at {Next}", next);
                await Task.Delay(next - this.clock.GetUtcNow(), this.clock, stoppingToken);

                var job = ImportJob.ForSync(this.clock.GetUtcNow());
                while (!this.jobs.TryEnqueue(job))
                {
                    this.logger.LogWarning("Synchronisation postponed: another import is running");
                    await Task.Delay(BusyRetry, this.clock, stoppingToken);
                }

                this.logger.LogInformation("Synchronisation {JobId} queued", job.Id);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The API is shutting down.
        }
    }

    private TimeZoneInfo FindZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(this.options.TimeZone);
        }
        catch (Exception exception) when (exception is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            this.logger.LogWarning("Time zone {TimeZone} unknown on this system, synchronisation scheduled in UTC", this.options.TimeZone);
            return TimeZoneInfo.Utc;
        }
    }
}
