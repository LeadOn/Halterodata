// <copyright file="StatsController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Application.Stats.Queries.Get;
using Halterodata_POC.Common.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Swashbuckle.AspNetCore.Annotations;

/// <summary>
/// Figures about the whole database.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[OutputCache(PolicyName = OutputCachePolicies.Data)]
public sealed class StatsController : ControllerBase
{
    private readonly ISender mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="StatsController"/> class.
    /// </summary>
    /// <param name="mediator">MediatR sender.</param>
    public StatsController(ISender mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Returns the counts, the competitions per season, and the success rates and best clubs of the current season.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet]
    [SwaggerOperation(Summary = "Get the figures of the whole database and of the current season.")]
    [ProducesResponseType<SiteStatsDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SiteStatsDto>> Get(CancellationToken cancellationToken)
    {
        return await this.mediator.Send(new GetSiteStatsQuery(), cancellationToken);
    }
}
