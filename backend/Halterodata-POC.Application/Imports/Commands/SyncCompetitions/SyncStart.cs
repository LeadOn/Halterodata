// <copyright file="SyncStart.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.SyncCompetitions;

using Halterodata_POC.Domain;

/// <summary>
/// Where the synchronisation of one season starts.
/// </summary>
/// <param name="After">Results are read for the closed competitions with a greater identifier.</param>
/// <param name="Stale">Open competitions too old to hold back the start, to report.</param>
public sealed record SyncStart(int After, IReadOnlyList<int> Stale)
{
    /// <summary>
    /// Computes the start of a season: just before its oldest open competition, so that every competition closed
    /// since the last synchronisation is read. Without any open competition, after the newest one already known.
    /// An open competition dated more than <paramref name="staleAfterDays"/> days ago is ignored: left open by
    /// mistake, it would make every synchronisation read the whole season again.
    /// </summary>
    /// <param name="competitions">The competitions of the season already in the database.</param>
    /// <param name="today">Today's date.</param>
    /// <param name="staleAfterDays">Days after which an open competition is ignored.</param>
    /// <returns>The start.</returns>
    public static SyncStart Compute(IReadOnlyCollection<KnownCompetition> competitions, DateTime today, int staleAfterDays)
    {
        var limit = today.Date.AddDays(-staleAfterDays);
        var open = competitions.Where(x => x.State == CompetitionState.Open).ToList();
        var stale = open.Where(x => x.Date < limit).Select(x => x.ScoresheetId).Order().ToList();
        var oldestOpen = open.Where(x => x.Date >= limit).Select(x => (int?)x.ScoresheetId).Min();

        var after = oldestOpen is int id
            ? id - 1
            : competitions.Select(x => (int?)x.ScoresheetId).Max() ?? 0;
        return new SyncStart(after, stale);
    }
}
