// <copyright file="ScoresheetClient.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.External.Scoresheet;

using System.Net;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Microsoft.Extensions.Logging;

/// <summary>
/// Reads Scoresheet over HTTP, one request at a time, retrying transient failures.
/// </summary>
public sealed class ScoresheetClient : IScoresheetClient
{
    /// <summary>
    /// Root of Scoresheet's pages.
    /// </summary>
    public static readonly Uri BaseAddress = new("https://scoresheet.ffhaltero.fr/scoresheet/");

    private const int MaxAttempts = 4;

    private readonly HttpClient httpClient;
    private readonly ILogger<ScoresheetClient> logger;
    private readonly TimeSpan retryDelay;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScoresheetClient"/> class.
    /// </summary>
    /// <param name="httpClient">Client whose base address is <see cref="BaseAddress"/>.</param>
    /// <param name="logger">Logger.</param>
    public ScoresheetClient(HttpClient httpClient, ILogger<ScoresheetClient> logger)
        : this(httpClient, logger, TimeSpan.FromSeconds(2))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ScoresheetClient"/> class.
    /// </summary>
    /// <param name="httpClient">Client whose base address is <see cref="BaseAddress"/>.</param>
    /// <param name="logger">Logger.</param>
    /// <param name="retryDelay">Delay before the first retry, doubled at each attempt.</param>
    internal ScoresheetClient(HttpClient httpClient, ILogger<ScoresheetClient> logger, TimeSpan retryDelay)
    {
        this.httpClient = httpClient;
        this.logger = logger;
        this.retryDelay = retryDelay;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ScoresheetSeasonRow>> GetSeasonsAsync(CancellationToken cancellationToken)
    {
        // The home page is the base address itself.
        var html = await this.GetPageAsync(string.Empty, cancellationToken);
        return ScoresheetHtmlParser.ParseSeasons(html);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ScoresheetCompetitionRow>> GetCompetitionsAsync(int seasonId, CancellationToken cancellationToken)
    {
        var html = await this.GetPageAsync(seasonId.ToString(System.Globalization.CultureInfo.InvariantCulture), cancellationToken);
        return ScoresheetHtmlParser.ParseCompetitions(html);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ScoresheetResultRow>> GetResultsAsync(int competitionId, bool isTeam, CancellationToken cancellationToken)
    {
        var path = isTeam ? $"team/competition/view/{competitionId}" : $"competition/view/{competitionId}";
        var html = await this.GetPageAsync(path, cancellationToken);

        var results = ScoresheetHtmlParser.ParseResults(html, isTeam, out var skippedRows);
        if (skippedRows > 0)
        {
            this.logger.LogWarning("Competition {CompetitionId}: {SkippedRows} result line(s) too short to be read", competitionId, skippedRows);
        }

        return results;
    }

    private static bool IsTransient(HttpStatusCode statusCode)
    {
        return statusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.RequestTimeout || (int)statusCode >= 500;
    }

    private static bool IsTransient(Exception exception, CancellationToken cancellationToken)
    {
        // A timeout surfaces as a cancellation that the caller did not ask for.
        return exception is HttpRequestException
            || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested);
    }

    private async Task<string> GetPageAsync(string path, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            HttpResponseMessage response;
            try
            {
                response = await this.httpClient.GetAsync(path, cancellationToken);
            }
            catch (Exception exception) when (attempt < MaxAttempts && IsTransient(exception, cancellationToken))
            {
                this.logger.LogWarning(exception, "Scoresheet unreachable on {Path}, attempt {Attempt}", path, attempt);
                await Task.Delay(this.RetryDelay(attempt), cancellationToken);
                continue;
            }

            using (response)
            {
                // Only a transient status is retried: a 404 will not go away by asking again.
                if (response.IsSuccessStatusCode || !IsTransient(response.StatusCode) || attempt == MaxAttempts)
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync(cancellationToken);
                }

                this.logger.LogWarning("Scoresheet answered {StatusCode} on {Path}, attempt {Attempt}", (int)response.StatusCode, path, attempt);
            }

            await Task.Delay(this.RetryDelay(attempt), cancellationToken);
        }
    }

    private TimeSpan RetryDelay(int attempt)
    {
        return this.retryDelay * Math.Pow(2, attempt - 1);
    }
}
