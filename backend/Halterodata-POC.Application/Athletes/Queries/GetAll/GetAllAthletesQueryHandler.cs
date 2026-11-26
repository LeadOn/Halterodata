// <copyright file="GetAllAthletesQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetAll;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;

/// <summary>
/// Handles <see cref="GetAllAthletesQuery"/>.
/// </summary>
public sealed class GetAllAthletesQueryHandler : IRequestHandler<GetAllAthletesQuery, ListResultDto<AthleteSummaryDto>>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllAthletesQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAllAthletesQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns one page of athletes, sorted by name then identifier.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<ListResultDto<AthleteSummaryDto>> Handle(GetAllAthletesQuery request, CancellationToken cancellationToken)
    {
        return this.context.Athletes
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.Id)
            .Select(AthleteProjections.ToSummary)
            .ToPageAsync(request.Page, request.PageSize, cancellationToken);
    }
}
