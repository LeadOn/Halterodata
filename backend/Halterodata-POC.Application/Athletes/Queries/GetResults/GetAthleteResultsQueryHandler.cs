// <copyright file="GetAthleteResultsQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetResults;

using Halterodata_POC.Application.Results;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetAthleteResultsQuery"/>.
/// </summary>
public sealed class GetAthleteResultsQueryHandler : IRequestHandler<GetAthleteResultsQuery, IReadOnlyList<AthleteResultDto>?>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAthleteResultsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAthleteResultsQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the results of the athlete, or <c>null</c> when the athlete does not exist.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The results, newest first, or <c>null</c>.</returns>
    public async Task<IReadOnlyList<AthleteResultDto>?> Handle(GetAthleteResultsQuery request, CancellationToken cancellationToken)
    {
        if (!await this.context.Athletes.AnyAsync(x => x.Id == request.AthleteId, cancellationToken))
        {
            return null;
        }

        var rows = await this.context.CompetitionDetails
            .Where(x => x.AthleteId == request.AthleteId)
            .ToRows()
            .ToListAsync(cancellationToken);

        // The totals of the other lifters of the same competitions give the rank, as on the competition page.
        var competitionIds = rows.Select(x => x.CompetitionId).Distinct().ToList();
        var rivals = await this.context.CompetitionDetails
            .Where(x => competitionIds.Contains(x.CompetitionId) && x.Total > 0)
            .Select(x => new { x.CompetitionId, x.Category, x.Serie, x.Total })
            .ToListAsync(cancellationToken);
        var seasons = (await this.context.GetSeasonsAsync(cancellationToken)).ToDictionary(x => x.Id);

        return rows
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CompetitionId)
            .Select(x => new AthleteResultDto
            {
                CompetitionId = x.CompetitionId,
                CompetitionName = x.CompetitionName,
                League = x.League,
                Date = x.Date,
                Season = x.SeasonId is int seasonId ? seasons.GetValueOrDefault(seasonId) : null,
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
                Rank = x.Total > 0
                    ? 1 + rivals.Count(r => r.CompetitionId == x.CompetitionId && r.Category == x.Category && r.Serie == x.Serie && r.Total > x.Total)
                    : null,
            })
            .ToList();
    }
}
