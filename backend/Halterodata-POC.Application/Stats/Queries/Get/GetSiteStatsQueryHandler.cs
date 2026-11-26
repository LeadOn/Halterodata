// <copyright file="GetSiteStatsQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Stats.Queries.Get;

using Halterodata_POC.Application.Results;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetSiteStatsQuery"/>.
/// </summary>
public sealed class GetSiteStatsQueryHandler : IRequestHandler<GetSiteStatsQuery, SiteStatsDto>
{
    /// <summary>
    /// Number of athletes whose best IWF points make the score of a club.
    /// </summary>
    public const int ClubScoreAthletes = 6;

    private const int TopClubs = 5;

    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetSiteStatsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetSiteStatsQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the figures.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The figures.</returns>
    public async Task<SiteStatsDto> Handle(GetSiteStatsQuery request, CancellationToken cancellationToken)
    {
        var seasons = await this.context.GetSeasonsAsync(cancellationToken);
        var season = seasons.FirstOrDefault();
        var perSeason = await this.context.Competitions
            .Where(x => x.SeasonId != null)
            .GroupBy(x => x.SeasonId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key.GetValueOrDefault(), x => x.Count, cancellationToken);

        List<ResultRow> seasonRows = season is null
            ? []
            : await this.context.CompetitionDetails
                .Where(x => x.Competition.SeasonId == season.Id)
                .ToRows()
                .ToListAsync(cancellationToken);

        return new SiteStatsDto
        {
            Competitions = await this.context.Competitions.CountAsync(cancellationToken),
            Athletes = await this.context.Athletes.CountAsync(cancellationToken),
            Clubs = await this.context.CompetitionDetails
                .Where(x => x.Club != null && x.Club != string.Empty)
                .Select(x => x.Club)
                .Distinct()
                .CountAsync(cancellationToken),
            Results = await this.context.CompetitionDetails.CountAsync(cancellationToken),
            Season = season,
            CompetitionsPerSeason = seasons
                .Reverse()
                .Select(x => new SeasonCountDto { Season = x, Competitions = perSeason.GetValueOrDefault(x.Id) })
                .ToList(),
            SeasonSuccess = ResultQueries.CountSuccess(seasonRows),
            TopClubs = ScoreClubs(seasonRows),
        };
    }

    private static List<ClubScoreDto> ScoreClubs(List<ResultRow> rows)
    {
        return rows
            .Where(x => !string.IsNullOrEmpty(x.Club) && x.Iwf > 0)

            // Rows without a club are filtered out just above.
            .GroupBy(x => x.Club!)
            .Select(g =>
            {
                var bests = g
                    .GroupBy(x => x.AthleteId)
                    .Select(a => a.Max(x => x.Iwf.GetValueOrDefault()))
                    .OrderByDescending(x => x)
                    .Take(ClubScoreAthletes)
                    .ToList();
                return new ClubScoreDto { Name = g.Key, Score = bests.Sum(), Athletes = bests.Count };
            })
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Name, StringComparer.Ordinal)
            .Take(TopClubs)
            .ToList();
    }
}
