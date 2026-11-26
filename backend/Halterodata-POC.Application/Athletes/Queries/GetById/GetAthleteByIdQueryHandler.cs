// <copyright file="GetAthleteByIdQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetById;

using Halterodata_POC.Application.Results;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetAthleteByIdQuery"/>.
/// </summary>
public sealed class GetAthleteByIdQueryHandler : IRequestHandler<GetAthleteByIdQuery, AthleteDto?>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAthleteByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAthleteByIdQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the athlete, or <c>null</c> when it does not exist.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The athlete, or <c>null</c>.</returns>
    public async Task<AthleteDto?> Handle(GetAthleteByIdQuery request, CancellationToken cancellationToken)
    {
        var athlete = await this.context.Athletes
            .Where(x => x.Id == request.Id)
            .Select(AthleteProjections.ToSummary)
            .FirstOrDefaultAsync(cancellationToken);

        if (athlete is null)
        {
            return null;
        }

        var results = this.context.CompetitionDetails.Where(x => x.AthleteId == request.Id);

        var categories = await results
            .Where(x => x.Category != null)
            .OrderByDescending(x => x.Competition.Date)
            .ThenByDescending(x => x.Id)
            .Select(x => x.Category)
            .ToListAsync(cancellationToken);

        var currentClub = await results
            .OrderByDescending(x => x.Competition.Date)
            .ThenByDescending(x => x.Id)
            .Select(x => x.Club)
            .FirstOrDefaultAsync(cancellationToken);

        // A result without body weight is an athlete registered but not weighed in: it carries no performance.
        var weighedIn = results.Where(x => x.BodyWeight != null);

        var lastStats = await weighedIn
            .OrderByDescending(x => x.Competition.Date)
            .ThenByDescending(x => x.Id)
            .Select(x => new StatRecapDto
            {
                Snatch = x.BestSnatch,
                Cj = x.BestCj,
                Total = x.Total,
                Iwf = x.Iwf,
                BodyWeight = x.BodyWeight,
                Serie = x.Serie,
                Category = x.Category,
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Each best is taken separately: the best snatch and the best total may come from different competitions.
        var bestStats = await weighedIn
            .GroupBy(x => x.AthleteId)
            .Select(g => new StatRecapDto
            {
                Snatch = g.Max(x => x.BestSnatch),
                Cj = g.Max(x => x.BestCj),
                Total = g.Max(x => x.Total),
                Iwf = g.Max(x => x.Iwf),
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new AthleteDto(athlete)
        {
            CurrentClub = currentClub,
            Sex = ResultQueries.ReadSex(categories),
            LastStats = lastStats ?? new StatRecapDto(),
            BestStats = bestStats ?? new StatRecapDto(),
        };
    }
}
