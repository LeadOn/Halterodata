// <copyright file="ResultQueries.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Results;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Reads results as flat rows, and the aggregates shared by athletes, clubs, rankings and statistics.
/// </summary>
public static class ResultQueries
{
    /// <summary>
    /// Projects results into flat rows, translated to SQL by EF Core.
    /// </summary>
    /// <param name="query">The results.</param>
    /// <returns>The rows.</returns>
    public static IQueryable<ResultRow> ToRows(this IQueryable<CompetitionDetail> query)
    {
        return query.Select(x => new ResultRow
        {
            AthleteId = x.AthleteId,
            LicenceId = x.Athlete.LicenceId,
            FullName = x.Athlete.FullName,
            BirthYear = x.Athlete.BirthYear,
            CountryCode = x.Athlete.CountryCode,
            Club = x.Club,
            Category = x.Category,
            Serie = x.Serie,
            BodyWeight = x.BodyWeight,
            Snatch1 = x.Snatch1,
            Snatch2 = x.Snatch2,
            Snatch3 = x.Snatch3,
            BestSnatch = x.BestSnatch,
            Cj1 = x.Cj1,
            Cj2 = x.Cj2,
            Cj3 = x.Cj3,
            BestCj = x.BestCj,
            Total = x.Total,
            Iwf = x.Iwf,
            CompetitionId = x.CompetitionId,
            CompetitionName = x.Competition.Name,
            League = x.Competition.League,
            Date = x.Competition.Date,
            SeasonId = x.Competition.SeasonId,
        });
    }

    /// <summary>
    /// Lists the seasons that have competitions, newest first: ordered by their latest competition, since season
    /// identifiers say nothing about the calendar.
    /// </summary>
    /// <param name="context">Database context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The seasons.</returns>
    public static async Task<IReadOnlyList<SeasonDto>> GetSeasonsAsync(
        this IApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        var latest = await context.Competitions
            .Where(x => x.SeasonId != null)
            .GroupBy(x => x.SeasonId)
            .Select(g => new { g.Key, Last = g.Max(x => x.Date) })
            .ToListAsync(cancellationToken);
        var names = await context.Seasons
            .Select(x => new SeasonDto { Id = x.Id, Name = x.Name })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        return latest
            .Where(x => x.Key.HasValue && names.ContainsKey(x.Key.Value))
            .OrderByDescending(x => x.Last)
            .ThenByDescending(x => x.Key)
            .Select(x => names[x.Key.GetValueOrDefault()])
            .ToList();
    }

    /// <summary>
    /// Counts the attempts made and attempted. A positive attempt is made, a negative one missed; 0 or <c>null</c>
    /// is an attempt not taken.
    /// </summary>
    /// <param name="rows">The results.</param>
    /// <returns>The counts.</returns>
    public static SuccessCountDto CountSuccess(IEnumerable<ResultRow> rows)
    {
        int snatchMade = 0, snatchAttempted = 0, cjMade = 0, cjAttempted = 0;
        foreach (var row in rows)
        {
            Count([row.Snatch1, row.Snatch2, row.Snatch3], ref snatchMade, ref snatchAttempted);
            Count([row.Cj1, row.Cj2, row.Cj3], ref cjMade, ref cjAttempted);
        }

        return new SuccessCountDto
        {
            SnatchMade = snatchMade,
            SnatchAttempted = snatchAttempted,
            CjMade = cjMade,
            CjAttempted = cjAttempted,
        };
    }

    /// <summary>
    /// Reads the sex of an athlete from their categories, most recent first.
    /// </summary>
    /// <param name="categoriesNewestFirst">The categories of the athlete's results, most recent first.</param>
    /// <returns><c>M</c>, <c>F</c>, or <c>null</c> when no category says it.</returns>
    public static string? ReadSex(IEnumerable<string?> categoriesNewestFirst)
    {
        return categoriesNewestFirst.Select(ResultCategory.Parse).FirstOrDefault(x => x is not null)?.Sex;
    }

    private static void Count(int?[] attempts, ref int made, ref int attempted)
    {
        foreach (var attempt in attempts)
        {
            if (attempt > 0)
            {
                made++;
                attempted++;
            }
            else if (attempt < 0)
            {
                attempted++;
            }
        }
    }
}
