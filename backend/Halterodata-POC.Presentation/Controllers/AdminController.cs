// <copyright file="AdminController.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using Halterodata_POC.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Admin endpoints, behind the <c>X-Api-Key</c> header. Left out of the public Swagger.
/// </summary>
[ApiController]
[Route("admin")]
[Produces("application/json")]
[ApiExplorerSettings(IgnoreApi = true)]
[ServiceFilter<AdminApiKeyFilter>]
public sealed class AdminController : ControllerBase
{
    private readonly ImportJobs jobs;
    private readonly TimeProvider clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminController"/> class.
    /// </summary>
    /// <param name="jobs">The import jobs.</param>
    /// <param name="clock">Clock.</param>
    public AdminController(ImportJobs jobs, TimeProvider clock)
    {
        this.jobs = jobs;
        this.clock = clock;
    }

    /// <summary>
    /// Starts a Scoresheet import in the background.
    /// </summary>
    /// <param name="request">Seasons and starting competition.</param>
    /// <returns>202 with the job, to follow at its location; 409 when an import is already running.</returns>
    [HttpPost("import")]
    [ProducesResponseType<ImportJobDto>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<ImportJobDto> StartImport([FromQuery] ImportRequest request)
    {
        var job = new ImportJob([.. request.Seasons.Distinct()], request.After, this.clock.GetUtcNow());
        if (!this.jobs.TryEnqueue(job))
        {
            return this.Problem(statusCode: StatusCodes.Status409Conflict, title: "An import is already running.");
        }

        return this.AcceptedAtAction(nameof(this.GetImport), new { id = job.Id }, job.ToDto());
    }

    /// <summary>
    /// Queues the synchronisation that otherwise runs every day: discovers the seasons, then imports the
    /// competitions of the current season, and of any season with a recent open one, from the oldest open one.
    /// </summary>
    /// <returns>The queued job, to follow with <see cref="GetImport"/>.</returns>
    [HttpPost("sync")]
    [ProducesResponseType<ImportJobDto>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<ImportJobDto> StartSync()
    {
        var job = ImportJob.ForSync(this.clock.GetUtcNow());
        if (!this.jobs.TryEnqueue(job))
        {
            return this.Problem(statusCode: StatusCodes.Status409Conflict, title: "An import is already running.");
        }

        return this.AcceptedAtAction(nameof(this.GetImport), new { id = job.Id }, job.ToDto());
    }

    /// <summary>
    /// Returns the status and report of an import.
    /// </summary>
    /// <param name="id">Job identifier.</param>
    /// <returns>The job; 404 when unknown, too old or lost by a restart.</returns>
    [HttpGet("import/{id:guid}")]
    [ProducesResponseType<ImportJobDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ImportJobDto> GetImport(Guid id)
    {
        var job = this.jobs.Find(id);
        return job is null ? this.NotFound() : job.ToDto();
    }
}
