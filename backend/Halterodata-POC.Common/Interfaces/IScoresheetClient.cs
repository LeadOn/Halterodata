// <copyright file="IScoresheetClient.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.Interfaces;

using Halterodata_POC.Common.DTOs;

/// <summary>
/// Reads Scoresheet, the federation's competition website.
/// </summary>
public interface IScoresheetClient
{
    /// <summary>
    /// Lists the seasons offered on the Scoresheet home page.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The seasons, as listed.</returns>
    /// <exception cref="HttpRequestException">When Scoresheet cannot be reached, after retries.</exception>
    /// <exception cref="InvalidDataException">When the page lists no season.</exception>
    Task<IReadOnlyList<ScoresheetSeasonRow>> GetSeasonsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Lists the competitions of a season.
    /// </summary>
    /// <param name="seasonId">Scoresheet season identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The competitions, as listed.</returns>
    /// <exception cref="HttpRequestException">When Scoresheet cannot be reached, after retries.</exception>
    /// <exception cref="InvalidDataException">When the page has no competition table.</exception>
    Task<IReadOnlyList<ScoresheetCompetitionRow>> GetCompetitionsAsync(int seasonId, CancellationToken cancellationToken);

    /// <summary>
    /// Reads the results of a competition.
    /// </summary>
    /// <param name="competitionId">Scoresheet competition identifier.</param>
    /// <param name="isTeam">Whether it is a team competition, whose page is different.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The results; empty when the page publishes none.</returns>
    /// <exception cref="HttpRequestException">When Scoresheet cannot be reached, after retries.</exception>
    Task<IReadOnlyList<ScoresheetResultRow>> GetResultsAsync(int competitionId, bool isTeam, CancellationToken cancellationToken);
}
