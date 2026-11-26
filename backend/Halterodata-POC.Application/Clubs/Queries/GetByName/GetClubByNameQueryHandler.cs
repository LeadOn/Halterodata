// <copyright file="GetClubByNameQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Clubs.Queries.GetByName;

using Halterodata_POC.Application.Results;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetClubByNameQuery"/>.
/// </summary>
public sealed class GetClubByNameQueryHandler : IRequestHandler<GetClubByNameQuery, ClubDto?>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetClubByNameQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetClubByNameQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the club, or <c>null</c> when no result carries its name.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The club, or <c>null</c>.</returns>
    public async Task<ClubDto?> Handle(GetClubByNameQuery request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var results = this.context.CompetitionDetails.Where(x => x.Club == name);
        if (!await results.AnyAsync(cancellationToken))
        {
            return null;
        }

        var clubSeasonIds = await results
            .Where(x => x.Competition.SeasonId != null)
            .Select(x => x.Competition.SeasonId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var allSeasons = await this.context.GetSeasonsAsync(cancellationToken);
        var seasons = allSeasons.Where(x => clubSeasonIds.Contains(x.Id)).ToList();
        var season = request.SeasonId is int seasonId
            ? allSeasons.FirstOrDefault(x => x.Id == seasonId)
            : seasons.FirstOrDefault();

        // A season asked for but unknown shows nothing rather than every season.
        if (request.SeasonId is not null || season is not null)
        {
            var shownId = season?.Id ?? request.SeasonId;
            results = results.Where(x => x.Competition.SeasonId == shownId);
        }

        var rows = await results.ToRows().ToListAsync(cancellationToken);

        return new ClubDto
        {
            Name = name,
            Season = season,
            Seasons = seasons,
            Athletes = RankAthletes(rows),
            Competitions = rows
                .GroupBy(x => x.CompetitionId)
                .Select(g => new ClubCompetitionDto
                {
                    Id = g.Key,
                    Name = g.First().CompetitionName,
                    Date = g.First().Date,
                    Athletes = g.Select(x => x.AthleteId).Distinct().Count(),
                })
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Id)
                .ToList(),
        };
    }

    private static List<ClubAthleteDto> RankAthletes(List<ResultRow> rows)
    {
        return rows
            .GroupBy(x => x.AthleteId)
            .Select(g =>
            {
                var newestFirst = g.OrderByDescending(x => x.Date).ThenByDescending(x => x.CompetitionId).ToList();

                // A result without body weight is an athlete registered but not weighed in: it carries no performance.
                var weighedIn = newestFirst.Where(x => x.BodyWeight != null).ToList();
                return new ClubAthleteDto
                {
                    Athlete = newestFirst[0].ToAthlete(),
                    Sex = ResultQueries.ReadSex(newestFirst.Select(x => x.Category)),
                    Category = newestFirst[0].Category,
                    BestSnatch = weighedIn.Max(x => x.BestSnatch),
                    BestCj = weighedIn.Max(x => x.BestCj),
                    BestTotal = weighedIn.Max(x => x.Total),
                    BestIwf = weighedIn.Max(x => x.Iwf),
                    Competitions = g.Select(x => x.CompetitionId).Distinct().Count(),
                    Success = ResultQueries.CountSuccess(g),
                };
            })
            .OrderByDescending(x => x.BestIwf.HasValue)
            .ThenByDescending(x => x.BestIwf)
            .ThenByDescending(x => x.BestTotal)
            .ThenBy(x => x.Athlete.FullName, StringComparer.Ordinal)
            .ThenBy(x => x.Athlete.Id)
            .ToList();
    }
}
