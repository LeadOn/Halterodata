// <copyright file="ClubController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Application.Clubs.Queries.GetAll;
using Halterodata_POC.Application.Clubs.Queries.GetByName;
using Halterodata_POC.Common.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Swashbuckle.AspNetCore.Annotations;

/// <summary>
/// Club endpoints. A club is identified by its name, as written by Scoresheet.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[OutputCache(PolicyName = OutputCachePolicies.Data)]
public sealed class ClubController : ControllerBase
{
    private readonly ISender mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClubController"/> class.
    /// </summary>
    /// <param name="mediator">MediatR sender.</param>
    public ClubController(ISender mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Returns one page of clubs, sorted by name.
    /// </summary>
    /// <param name="request">Pagination and keywords.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet]
    [SwaggerOperation(Summary = "Get clubs, sorted by name, optionally filtered by keywords.")]
    [ProducesResponseType<ListResultDto<ClubSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListResultDto<ClubSummaryDto>>> GetAll(
        [FromQuery] SearchPageRequest request,
        CancellationToken cancellationToken)
    {
        return await this.mediator.Send(
            new GetAllClubsQuery { Page = request.Page, PageSize = request.Size, Keywords = request.Keywords },
            cancellationToken);
    }

    /// <summary>
    /// Returns a club over one season: its athletes ranked by IWF points and its competitions.
    /// </summary>
    /// <param name="request">Club name and season.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The club.</returns>
    [HttpGet("detail")]
    [SwaggerOperation(Summary = "Get a club over one season, its athletes ranked by IWF points.")]
    [ProducesResponseType<ClubDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClubDto>> GetByName([FromQuery] ClubRequest request, CancellationToken cancellationToken)
    {
        var club = await this.mediator.Send(
            new GetClubByNameQuery { Name = request.Name, SeasonId = request.Season },
            cancellationToken);
        return club is null ? this.NotFound() : club;
    }
}
