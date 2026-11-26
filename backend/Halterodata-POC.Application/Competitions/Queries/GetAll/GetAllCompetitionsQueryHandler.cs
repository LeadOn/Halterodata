// <copyright file="GetAllCompetitionsQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetAll;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;

/// <summary>
/// Handles <see cref="GetAllCompetitionsQuery"/>.
/// </summary>
public sealed class GetAllCompetitionsQueryHandler : IRequestHandler<GetAllCompetitionsQuery, ListResultDto<CompetitionDto>>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllCompetitionsQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAllCompetitionsQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns one page of competitions.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<ListResultDto<CompetitionDto>> Handle(GetAllCompetitionsQuery request, CancellationToken cancellationToken)
    {
        return this.context.Competitions
            .WhereMatches(request.Keywords)
            .OrderByNewest()
            .Select(CompetitionQueryExtensions.ToDto)
            .ToPageAsync(request.Page, request.PageSize, cancellationToken);
    }
}
