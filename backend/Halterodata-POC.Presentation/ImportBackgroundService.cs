// <copyright file="ImportBackgroundService.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

using Halterodata_POC.Application.Imports.Commands.ImportSeasons;
using Halterodata_POC.Application.Imports.Commands.SyncCompetitions;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;

/// <summary>
/// Runs the queued Scoresheet imports, one at a time, then empties the data cache so the API serves the new data.
/// </summary>
public sealed class ImportBackgroundService : BackgroundService
{
    private readonly ImportJobs jobs;
    private readonly IServiceScopeFactory scopeFactory;
    private readonly IOutputCacheStore cache;
    private readonly TimeProvider clock;
    private readonly ILogger<ImportBackgroundService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportBackgroundService"/> class.
    /// </summary>
    /// <param name="jobs">The import jobs.</param>
    /// <param name="scopeFactory">Creates one dependency scope (and database context) per job.</param>
    /// <param name="cache">Output cache of the data routes.</param>
    /// <param name="clock">Clock.</param>
    /// <param name="logger">Logger.</param>
    public ImportBackgroundService(
        ImportJobs jobs,
        IServiceScopeFactory scopeFactory,
        IOutputCacheStore cache,
        TimeProvider clock,
        ILogger<ImportBackgroundService> logger)
    {
        this.jobs = jobs;
        this.scopeFactory = scopeFactory;
        this.cache = cache;
        this.clock = clock;
        this.logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var job in this.jobs.Queue.ReadAllAsync(stoppingToken))
            {
                await this.RunAsync(job, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The API is shutting down.
        }
    }

    private async Task RunAsync(ImportJob job, CancellationToken stoppingToken)
    {
        job.Start(this.clock.GetUtcNow());
        this.logger.LogInformation("{Kind} {JobId} started: seasons {Seasons}, after {After}", job.Kind, job.Id, job.Seasons, job.After);

        try
        {
            using (var scope = this.scopeFactory.CreateScope())
            {
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                if (job.Kind == ImportJobKind.Sync)
                {
                    await sender.Send(new SyncCompetitionsCommand { Report = job.Report }, stoppingToken);
                }
                else
                {
                    await sender.Send(
                        new ImportSeasonsCommand { Seasons = job.Seasons, After = job.After, Report = job.Report },
                        stoppingToken);
                }
            }

            job.Succeed(this.clock.GetUtcNow());
            this.logger.LogInformation("Import {JobId} succeeded: {Report}", job.Id, job.Report.ToDto());
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            job.Fail(this.clock.GetUtcNow(), "Interrupted by the API shutting down.");
            throw;
        }
        catch (Exception exception)
        {
            job.Fail(this.clock.GetUtcNow(), exception.Message);
            this.logger.LogError(exception, "Import {JobId} failed", job.Id);
        }
        finally
        {
            // Even a failed import may have saved some competitions.
            await this.cache.EvictByTagAsync(OutputCachePolicies.DataTag, CancellationToken.None);
        }
    }
}
