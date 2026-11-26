// <copyright file="CompetitionController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Application.Competitions.Queries.GetAll;
using Halterodata_POC.Application.Competitions.Queries.GetById;
using Halterodata_POC.Application.Competitions.Queries.GetByScoresheetId;
using Halterodata_POC.Common.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Swashbuckle.AspNetCore.Annotations;

/// <summary>
/// Competition endpoints.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[OutputCache(PolicyName = OutputCachePolicies.Data)]
public sealed class CompetitionController : ControllerBase
{
    private readonly ISender mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompetitionController"/> class.
    /// </summary>
    /// <param name="mediator">MediatR sender.</param>
    public CompetitionController(ISender mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Returns one page of competitions, newest first.
    /// </summary>
    /// <param name="request">Pagination and keywords.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet]
    [SwaggerOperation(Summary = "Get competitions, newest first, optionally filtered by keywords.")]
    [ProducesResponseType<ListResultDto<CompetitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListResultDto<CompetitionDto>>> GetAll(
        [FromQuery] SearchPageRequest request,
        CancellationToken cancellationToken)
    {
        return await this.mediator.Send(
            new GetAllCompetitionsQuery { Page = request.Page, PageSize = request.Size, Keywords = request.Keywords },
            cancellationToken);
    }

    /// <summary>
    /// Returns a competition with all its results.
    /// </summary>
    /// <param name="competitionId">Competition identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The competition.</returns>
    [HttpGet("{competitionId:int}")]
    [SwaggerOperation(Summary = "Get a competition with all its results, in Scoresheet order.")]
    [ProducesResponseType<CompetitionDetailedDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompetitionDetailedDto>> GetById(int competitionId, CancellationToken cancellationToken)
    {
        var competition = await this.mediator.Send(new GetCompetitionByIdQuery { Id = competitionId }, cancellationToken);
        return competition is null ? this.NotFound() : competition;
    }

    /// <summary>
    /// Returns a competition, by its Scoresheet identifier, with all its results.
    /// </summary>
    /// <param name="scoresheetId">Scoresheet identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The competition.</returns>
    [HttpGet("scoresheet/{scoresheetId:int}")]
    [SwaggerOperation(Summary = "Get a competition by its Scoresheet identifier, with all its results.")]
    [ProducesResponseType<CompetitionDetailedDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompetitionDetailedDto>> GetByScoresheetId(int scoresheetId, CancellationToken cancellationToken)
    {
        var competition = await this.mediator.Send(
            new GetCompetitionByScoresheetIdQuery { ScoresheetId = scoresheetId },
            cancellationToken);
        return competition is null ? this.NotFound() : competition;
    }
}
