// <copyright file="AthleteController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Application.Athletes.Queries.GetAll;
using Halterodata_POC.Application.Athletes.Queries.GetById;
using Halterodata_POC.Application.Athletes.Queries.GetResults;
using Halterodata_POC.Application.Competitions.Queries.GetByAthleteId;
using Halterodata_POC.Common.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Swashbuckle.AspNetCore.Annotations;

/// <summary>
/// Athlete endpoints.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
[OutputCache(PolicyName = OutputCachePolicies.Data)]
public sealed class AthleteController : ControllerBase
{
    private readonly ISender mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="AthleteController"/> class.
    /// </summary>
    /// <param name="mediator">MediatR sender.</param>
    public AthleteController(ISender mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>
    /// Returns one page of athletes, sorted by name, optionally filtered by name or licence.
    /// </summary>
    /// <param name="request">Pagination and keywords.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet]
    [SwaggerOperation(Summary = "Get athletes, sorted by name, optionally filtered by name or licence.")]
    [ProducesResponseType<ListResultDto<AthleteListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ListResultDto<AthleteListItemDto>>> GetAll(
        [FromQuery] SearchPageRequest request,
        CancellationToken cancellationToken)
    {
        return await this.mediator.Send(
            new GetAllAthletesQuery { Page = request.Page, PageSize = request.Size, Keywords = request.Keywords },
            cancellationToken);
    }

    /// <summary>
    /// Returns an athlete with their current club and performances.
    /// </summary>
    /// <param name="athleteId">Athlete identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The athlete.</returns>
    [HttpGet("{athleteId:int}")]
    [SwaggerOperation(Summary = "Get an athlete with their current club, last and best performances.")]
    [ProducesResponseType<AthleteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AthleteDto>> GetById(int athleteId, CancellationToken cancellationToken)
    {
        var athlete = await this.mediator.Send(new GetAthleteByIdQuery { Id = athleteId }, cancellationToken);
        return athlete is null ? this.NotFound() : athlete;
    }

    /// <summary>
    /// Returns one page of the competitions of an athlete, newest first.
    /// </summary>
    /// <param name="athleteId">Athlete identifier.</param>
    /// <param name="request">Pagination and keywords.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("{athleteId:int}/competition")]
    [SwaggerOperation(Summary = "Get the competitions of an athlete, newest first.")]
    [ProducesResponseType<ListResultDto<CompetitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ListResultDto<CompetitionDto>>> GetCompetitions(
        int athleteId,
        [FromQuery] SearchPageRequest request,
        CancellationToken cancellationToken)
    {
        var competitions = await this.mediator.Send(
            new GetCompetitionsByAthleteIdQuery
            {
                AthleteId = athleteId,
                Page = request.Page,
                PageSize = request.Size,
                Keywords = request.Keywords,
            },
            cancellationToken);
        return competitions is null ? this.NotFound() : competitions;
    }

    /// <summary>
    /// Returns every result of an athlete, newest first, with the competition, the season and the rank.
    /// </summary>
    /// <param name="athleteId">Athlete identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The results.</returns>
    [HttpGet("{athleteId:int}/result")]
    [SwaggerOperation(Summary = "Get every result of an athlete, newest first, with attempts, season and rank.")]
    [ProducesResponseType<IReadOnlyList<AthleteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AthleteResultDto>>> GetResults(int athleteId, CancellationToken cancellationToken)
    {
        var results = await this.mediator.Send(new GetAthleteResultsQuery { AthleteId = athleteId }, cancellationToken);
        return results is null ? this.NotFound() : this.Ok(results);
    }
}
