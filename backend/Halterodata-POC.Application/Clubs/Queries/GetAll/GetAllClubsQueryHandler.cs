// <copyright file="GetAllClubsQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Clubs.Queries.GetAll;

using Halterodata_POC.Application.Competitions;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetAllClubsQuery"/>. A club is not an entity: it is the club name written on the results.
/// </summary>
public sealed class GetAllClubsQueryHandler : IRequestHandler<GetAllClubsQuery, ListResultDto<ClubSummaryDto>>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllClubsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAllClubsQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the page of clubs.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    public async Task<ListResultDto<ClubSummaryDto>> Handle(GetAllClubsQuery request, CancellationToken cancellationToken)
    {
        var results = this.context.CompetitionDetails.Where(x => x.Club != null && x.Club != string.Empty);
        if (!string.IsNullOrWhiteSpace(request.Keywords))
        {
            var pattern = CompetitionQueryExtensions.ContainsPattern(request.Keywords);

            // The club cannot be null here: the results without one are filtered out above.
            results = results.Where(x => EF.Functions.Like(x.Club!.ToLower(), pattern, CompetitionQueryExtensions.LikeEscapeCharacter));
        }

        // The club name is the group key, hence unique: sorting on it gives a stable pagination. It is never null,
        // the results without a club being filtered out above.
        return await results
            .GroupBy(x => x.Club!)
            .Select(g => new ClubSummaryDto
            {
                Name = g.Key,
                Athletes = g.Select(x => x.AthleteId).Distinct().Count(),
                Results = g.Count(),
            })
            .OrderBy(x => x.Name)
            .ToPageAsync(request.Page, request.PageSize, cancellationToken);
    }
}
