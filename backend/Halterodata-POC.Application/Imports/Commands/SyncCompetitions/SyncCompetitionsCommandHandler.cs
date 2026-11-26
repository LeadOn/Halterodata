// <copyright file="SyncCompetitionsCommandHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.SyncCompetitions;

using Halterodata_POC.Application.Imports.Commands.ImportSeasons;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="SyncCompetitionsCommand"/>. The import itself is the one of <see cref="ImportSeasonsCommand"/>,
/// run season by season with the start computed here.
/// </summary>
public sealed class SyncCompetitionsCommandHandler : IRequestHandler<SyncCompetitionsCommand>
{
    private readonly IImportDbContext context;
    private readonly IScoresheetClient scoresheet;
    private readonly TimeProvider clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="SyncCompetitionsCommandHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    /// <param name="scoresheet">Scoresheet client.</param>
    /// <param name="clock">Clock, for today's date.</param>
    public SyncCompetitionsCommandHandler(IImportDbContext context, IScoresheetClient scoresheet, TimeProvider clock)
    {
        this.context = context;
        this.scoresheet = scoresheet;
        this.clock = clock;
    }

    /// <summary>
    /// Runs the synchronisation.
    /// </summary>
    /// <param name="request">The command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task Handle(SyncCompetitionsCommand request, CancellationToken cancellationToken)
    {
        var report = request.Report;
        var current = await this.DiscoverSeasonsAsync(report, cancellationToken);
        if (current is null)
        {
            return;
        }

        var known = await this.context.Competitions
            .Where(x => x.Season != null)
            .Select(x => new { Season = x.Season!.ScoresheetId, Competition = new KnownCompetition(x.ScoresheetId, x.State, x.Date) })
            .ToListAsync(cancellationToken);
        var bySeason = known.ToLookup(x => x.Season, x => x.Competition);
        var today = this.clock.GetUtcNow().UtcDateTime.Date;
        var limit = today.AddDays(-SyncCompetitionsCommand.StaleAfterDays);

        // The current season, and any older one that still has a recent open competition (at the turn of the
        // season, the last competitions of the old one close after the new one has opened).
        var seasons = bySeason
            .Where(g => g.Any(x => x.State == CompetitionState.Open && x.Date >= limit))
            .Select(g => g.Key)
            .Append(current.Value)
            .Distinct()
            .Order()
            .ToList();

        var import = new ImportSeasonsCommandHandler(this.context, this.scoresheet);
        foreach (var season in seasons)
        {
            var start = SyncStart.Compute([.. bySeason[season]], today, SyncCompetitionsCommand.StaleAfterDays);
            report.Step($"season {season}: competitions after {start.After}");
            if (start.Stale.Count > 0)
            {
                report.Warn($"season {season}: open for more than {SyncCompetitionsCommand.StaleAfterDays} days, ignored for the start: {string.Join(", ", start.Stale)}");
            }

            await import.Handle(
                new ImportSeasonsCommand { Seasons = [season], After = start.After, Report = report },
                cancellationToken);
        }
    }

    /// <summary>
    /// Reads the seasons listed by Scoresheet and creates the missing ones.
    /// </summary>
    /// <returns>The Scoresheet identifier of the current (most recent) season, or <c>null</c> when unreadable.</returns>
    private async Task<int?> DiscoverSeasonsAsync(ImportReport report, CancellationToken cancellationToken)
    {
        IReadOnlyList<ScoresheetSeasonRow> rows;
        try
        {
            rows = await this.scoresheet.GetSeasonsAsync(cancellationToken);
        }
        catch (Exception exception) when (ImportSeasonsCommandHandler.IsSourceFailure(exception, cancellationToken))
        {
            report.Fail($"season list: {exception.Message}");
            return null;
        }

        var existing = await this.context.Seasons.Select(x => x.ScoresheetId).ToListAsync(cancellationToken);
        var seen = new HashSet<int>(existing);
        int? current = null;
        foreach (var row in rows)
        {
            int id;
            string name;
            try
            {
                id = ScoresheetValues.ParseInt(row.Id, "season id");
                name = ScoresheetValues.ParseSeasonName(row.Name);
            }
            catch (FormatException exception)
            {
                report.Reject($"season \"{row.Name}\": {exception.Message}");
                continue;
            }

            current = Math.Max(current ?? id, id);
            if (seen.Add(id))
            {
                this.context.Seasons.Add(new Season { ScoresheetId = id, Name = name });
                report.CountSeasonCreated();
            }
        }

        await this.context.SaveChangesAsync(cancellationToken);
        if (current is null)
        {
            report.Fail("season list: no season found");
        }

        return current;
    }
}
