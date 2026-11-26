// <copyright file="RankingController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Application.Rankings;
using Halterodata_POC.Application.Rankings.Queries.Get;
using Halterodata_POC.Common.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Swashbuckle.AspNetCore.Annotations;

/// <summary>
/// Ranking endpoints.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[OutputCache(PolicyName = OutputCachePolicies.Data)]
public sealed class RankingController : ControllerBase
{
    private readonly ISender mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="RankingController"/> class.
    /// </summary>
    /// <param name="mediator">MediatR sender.</param>
    public RankingController(ISender mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Returns the rankings of a season, one per weight class.
    /// </summary>
    /// <param name="request">Season, sex, age group, value ranked and number of lines.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The rankings.</returns>
    [HttpGet]
    [SwaggerOperation(Summary = "Get the rankings of a season, one per weight class.")]
    [ProducesResponseType<RankingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RankingDto>> Get([FromQuery] RankingRequest request, CancellationToken cancellationToken)
    {
        var sortBy = request.SortBy switch
        {
            "iwf" => RankingSort.Iwf,
            "snatch" => RankingSort.Snatch,
            "cj" => RankingSort.Cj,
            _ => RankingSort.Total,
        };
        var query = new GetRankingsQuery
        {
            SeasonId = request.Season,
            Sex = request.Sex,
            AgeGroup = request.AgeGroup,
            SortBy = sortBy,
            Top = request.Top,
            Weight = request.Weight,
        };
        return await this.mediator.Send(query, cancellationToken);
    }
}
