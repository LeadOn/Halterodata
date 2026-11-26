// <copyright file="GetCompetitionByIdQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions.Queries.GetById;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using MediatR;

/// <summary>
/// Handles <see cref="GetCompetitionByIdQuery"/>.
/// </summary>
public sealed class GetCompetitionByIdQueryHandler : IRequestHandler<GetCompetitionByIdQuery, CompetitionDetailedDto?>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetCompetitionByIdQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetCompetitionByIdQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns the competition with its results.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The competition, or <c>null</c> when it does not exist.</returns>
    public Task<CompetitionDetailedDto?> Handle(GetCompetitionByIdQuery request, CancellationToken cancellationToken)
    {
        return this.context.GetDetailedAsync(x => x.Id == request.Id, cancellationToken);
    }
}
