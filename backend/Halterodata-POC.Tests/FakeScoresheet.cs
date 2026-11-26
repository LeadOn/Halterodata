namespace Halterodata_POC.Tests;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.External.Scoresheet;

/// <summary>Serves the given pages through the real parser; any other page fails as unreachable.</summary>
public sealed class FakeScoresheet : IScoresheetClient
{
    private readonly Dictionary<int, string> seasons = [];
    private readonly Dictionary<int, string> results = [];
    private string? home;

    public List<int> ResultsRead { get; } = [];

    public void Home(params (int Id, string Name)[] seasonList) => this.home = ScoresheetPages.Home(seasonList);

    public void Season(int id, params string[] rows) => this.seasons[id] = ScoresheetPages.Season(rows);

    public void Results(int competitionId, params string[] rows) => this.results[competitionId] = ScoresheetPages.Results(false, rows);

    public Task<IReadOnlyList<ScoresheetSeasonRow>> GetSeasonsAsync(CancellationToken cancellationToken) =>
        this.home is not null
            ? Task.FromResult(ScoresheetHtmlParser.ParseSeasons(this.home))
            : throw new HttpRequestException("no page");

    public Task<IReadOnlyList<ScoresheetCompetitionRow>> GetCompetitionsAsync(int seasonId, CancellationToken cancellationToken) =>
        this.seasons.TryGetValue(seasonId, out var html)
            ? Task.FromResult(ScoresheetHtmlParser.ParseCompetitions(html))
            : throw new HttpRequestException("no page");

    public Task<IReadOnlyList<ScoresheetResultRow>> GetResultsAsync(int competitionId, bool isTeam, CancellationToken cancellationToken)
    {
        this.ResultsRead.Add(competitionId);
        return this.results.TryGetValue(competitionId, out var html)
            ? Task.FromResult(ScoresheetHtmlParser.ParseResults(html, isTeam, out _))
            : throw new HttpRequestException("no page");
    }
}
