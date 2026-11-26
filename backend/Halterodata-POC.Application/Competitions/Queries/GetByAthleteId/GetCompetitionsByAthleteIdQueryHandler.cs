// <copyright file="GetCompetitionsByAthleteIdQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetByAthleteId;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetCompetitionsByAthleteIdQuery"/>.
/// </summary>
public sealed class GetCompetitionsByAthleteIdQueryHandler : IRequestHandler<GetCompetitionsByAthleteIdQuery, ListResultDto<CompetitionDto>?>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetCompetitionsByAthleteIdQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetCompetitionsByAthleteIdQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns one page of the athlete's competitions.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page, or <c>null</c> when the athlete does not exist.</returns>
    public async Task<ListResultDto<CompetitionDto>?> Handle(GetCompetitionsByAthleteIdQuery request, CancellationToken cancellationToken)
    {
        if (!await this.context.Athletes.AnyAsync(x => x.Id == request.AthleteId, cancellationToken))
        {
            return null;
        }

        return await this.context.Competitions
            .Where(c => c.Details.Any(d => d.AthleteId == request.AthleteId))
            .WhereMatches(request.Keywords)
            .OrderByNewest()
            .Select(CompetitionQueryExtensions.ToDto)
            .ToPageAsync(request.Page, request.PageSize, cancellationToken);
    }
}
