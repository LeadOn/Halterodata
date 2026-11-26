// <copyright file="ImportReport.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports;

using Halterodata_POC.Common.DTOs;

/// <summary>
/// Progress of a running import. Written by the import, read at any time by the status route: thread-safe.
/// </summary>
public sealed class ImportReport
{
    private readonly Lock gate = new();
    private readonly List<string> failures = [];
    private readonly List<string> rejections = [];
    private readonly List<string> warnings = [];
    private readonly List<string> steps = [];
    private int seasonsCreated;
    private int competitionsCreated;
    private int competitionsUpdated;
    private int competitionsToRead;
    private int competitionsRead;
    private int athletesCreated;
    private int resultsCreated;
    private int resultsUpdated;

    /// <summary>
    /// Counts a season discovered on Scoresheet and created.
    /// </summary>
    public void CountSeasonCreated() => this.Update(() => this.seasonsCreated++);

    /// <summary>
    /// Notes a step of a synchronisation, such as where a season starts.
    /// </summary>
    /// <param name="message">What is done.</param>
    public void Step(string message) => this.Update(() => this.steps.Add(message));

    /// <summary>
    /// Counts a competition, created or updated.
    /// </summary>
    /// <param name="created">Whether it was created.</param>
    public void CountCompetition(bool created) => this.Update(() => _ = created ? this.competitionsCreated++ : this.competitionsUpdated++);

    /// <summary>
    /// Adds competitions whose results are to be read.
    /// </summary>
    /// <param name="count">How many.</param>
    public void AddCompetitionsToRead(int count) => this.Update(() => this.competitionsToRead += count);

    /// <summary>
    /// Counts a competition whose results were read, successfully or not.
    /// </summary>
    public void CountCompetitionRead() => this.Update(() => this.competitionsRead++);

    /// <summary>
    /// Counts a created athlete.
    /// </summary>
    public void CountAthleteCreated() => this.Update(() => this.athletesCreated++);

    /// <summary>
    /// Counts a result, created or updated.
    /// </summary>
    /// <param name="created">Whether it was created.</param>
    public void CountResult(bool created) => this.Update(() => _ = created ? this.resultsCreated++ : this.resultsUpdated++);

    /// <summary>
    /// Records a page that could not be read.
    /// </summary>
    /// <param name="message">What failed.</param>
    public void Fail(string message) => this.Update(() => this.failures.Add(message));

    /// <summary>
    /// Records a line that was not imported.
    /// </summary>
    /// <param name="message">Which line, and why.</param>
    public void Reject(string message) => this.Update(() => this.rejections.Add(message));

    /// <summary>
    /// Records a line imported with a fallback value.
    /// </summary>
    /// <param name="message">Which line, and what was assumed.</param>
    public void Warn(string message) => this.Update(() => this.warnings.Add(message));

    /// <summary>
    /// Copies the current state.
    /// </summary>
    /// <returns>The report as it stands.</returns>
    public ImportReportDto ToDto()
    {
        lock (this.gate)
        {
            return new ImportReportDto
            {
                SeasonsCreated = this.seasonsCreated,
                CompetitionsCreated = this.competitionsCreated,
                CompetitionsUpdated = this.competitionsUpdated,
                CompetitionsToRead = this.competitionsToRead,
                CompetitionsRead = this.competitionsRead,
                AthletesCreated = this.athletesCreated,
                ResultsCreated = this.resultsCreated,
                ResultsUpdated = this.resultsUpdated,
                Failures = [.. this.failures],
                Rejections = [.. this.rejections],
                Warnings = [.. this.warnings],
                Steps = [.. this.steps],
            };
        }
    }

    private void Update(Action change)
    {
        lock (this.gate)
        {
            change();
        }
    }
}
