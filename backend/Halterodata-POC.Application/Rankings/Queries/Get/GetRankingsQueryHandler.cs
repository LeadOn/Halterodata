// <copyright file="GetRankingsQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Rankings.Queries.Get;

using Halterodata_POC.Application.Results;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetRankingsQuery"/>. Each athlete appears once per weight class, with their best value of the
/// season; equal values share a rank.
/// </summary>
public sealed class GetRankingsQueryHandler : IRequestHandler<GetRankingsQuery, RankingDto>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetRankingsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetRankingsQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the rankings.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The rankings.</returns>
    public async Task<RankingDto> Handle(GetRankingsQuery request, CancellationToken cancellationToken)
    {
        var seasons = await this.context.GetSeasonsAsync(cancellationToken);
        var season = request.SeasonId is int seasonId ? seasons.FirstOrDefault(x => x.Id == seasonId) : seasons.FirstOrDefault();

        List<ResultRow> rows = season is null
            ? []
            : await this.context.CompetitionDetails
                .Where(x => x.Competition.SeasonId == season.Id && x.BodyWeight != null && x.Category != null)
                .ToRows()
                .ToListAsync(cancellationToken);

        // The weight class is read on each result: the classes change from one season to the next.
        var categories = rows
            .Select(row => (Row: row, Parts: ResultCategory.Parse(row.Category)))
            .Where(x => x.Parts is not null && x.Parts.Sex == request.Sex && x.Parts.AgeGroup == request.AgeGroup)

            // Unreadable categories are filtered out just above.
            .GroupBy(x => x.Parts!.Weight)
            .Where(g => request.Weight is null || g.Key == request.Weight)
            .Select(g => Rank(g.Key, g.Select(x => x.Row), request.SortBy, request.Top))
            .OrderBy(x => ResultCategory.WeightOrder(x.Weight))
            .ThenBy(x => x.Weight, StringComparer.Ordinal)
            .ToList();

        return new RankingDto
        {
            Season = season,
            Seasons = seasons,
            Sex = request.Sex,
            AgeGroup = request.AgeGroup,
            SortBy = request.SortBy.ToString().ToLowerInvariant(),
            Categories = categories,
        };
    }

    private static RankingCategoryDto Rank(string weight, IEnumerable<ResultRow> rows, RankingSort sortBy, int top)
    {
        // Best result of each athlete; the earliest one wins a tie, as it was lifted first.
        var bests = rows
            .Select(row => (Row: row, Value: ValueOf(row, sortBy)))
            .Where(x => x.Value > 0)
            .GroupBy(x => x.Row.AthleteId)
            .Select(g => g.OrderByDescending(x => x.Value).ThenBy(x => x.Row.Date).ThenBy(x => x.Row.CompetitionId).First())
            .OrderByDescending(x => x.Value)
            .ThenBy(x => x.Row.Date)
            .ThenBy(x => x.Row.FullName, StringComparer.Ordinal)
            .ThenBy(x => x.Row.AthleteId)
            .ToList();

        var lines = new List<RankingRowDto>();
        for (var i = 0; i < bests.Count && i < top; i++)
        {
            var (row, value) = bests[i];
            var rank = i > 0 && bests[i - 1].Value == value ? lines[i - 1].Rank : i + 1;
            lines.Add(new RankingRowDto
            {
                Rank = rank,
                Athlete = row.ToAthlete(),
                Club = row.Club,
                Value = value.GetValueOrDefault(),
                CompetitionId = row.CompetitionId,
            });
        }

        return new RankingCategoryDto { Weight = weight, Count = bests.Count, Rows = lines };
    }

    private static decimal? ValueOf(ResultRow row, RankingSort sortBy)
    {
        return sortBy switch
        {
            RankingSort.Iwf => row.Iwf,
            RankingSort.Snatch => row.BestSnatch,
            RankingSort.Cj => row.BestCj,
            _ => row.Total,
        };
    }
}
