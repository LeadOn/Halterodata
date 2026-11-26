namespace Halterodata_POC.Tests;

using Halterodata_POC.Application.Imports;
using Halterodata_POC.Application.Imports.Commands.ImportSeasons;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using Halterodata_POC.External.Scoresheet;
using Microsoft.EntityFrameworkCore;

public sealed class ImportSeasonsTests : IDisposable
{
    private readonly TestDatabase database = new();
    private readonly FakeScoresheet scoresheet = new();

    public void Dispose() => this.database.Dispose();

    [Fact]
    public async Task Importing_twice_updates_instead_of_duplicating()
    {
        this.scoresheet.Season(9, ScoresheetPages.SeasonRow(12, "Coupe", type: "Equipes"));
        this.scoresheet.Results(12, ScoresheetPages.ResultRow("1001", "ABEL Anne"));

        var first = await this.ImportAsync([9]);
        var second = await this.ImportAsync([9]);

        Assert.Equal((1, 0, 1, 1, 0), (first.CompetitionsCreated, first.CompetitionsUpdated, first.AthletesCreated, first.ResultsCreated, first.ResultsUpdated));
        Assert.Equal((0, 1, 0, 0, 1), (second.CompetitionsCreated, second.CompetitionsUpdated, second.AthletesCreated, second.ResultsCreated, second.ResultsUpdated));

        using var context = this.database.CreateContext();
        var competition = Assert.Single(context.Competitions);
        Assert.True(competition.Type);
        Assert.Equal(CompetitionGender.Female, competition.Gender);
        Assert.Equal(new DateTime(2024, 10, 12), competition.Date);
        var detail = Assert.Single(context.CompetitionDetails.Include(x => x.Athlete));
        Assert.Equal("Anne ABEL", detail.Athlete.FullName);
        Assert.Equal(1996, detail.Athlete.BirthYear);
        Assert.Equal(58.40m, detail.BodyWeight);
        Assert.Equal(-63, detail.Snatch2);
        Assert.Equal(201.123m, detail.Iwf);
    }

    [Fact]
    public async Task Results_are_only_read_for_closed_competitions_after_the_given_identifier()
    {
        this.scoresheet.Season(
            9,
            ScoresheetPages.SeasonRow(10, "Old"),
            ScoresheetPages.SeasonRow(20, "Open", state: "Open"),
            ScoresheetPages.SeasonRow(30, "New"));
        this.scoresheet.Results(30, ScoresheetPages.ResultRow("1001", "ABEL Anne"));

        var report = await this.ImportAsync([9], after: 10);

        Assert.Equal(3, report.CompetitionsCreated);
        Assert.Equal((1, 1), (report.CompetitionsToRead, report.CompetitionsRead));
        Assert.Equal([30], this.scoresheet.ResultsRead);
    }

    [Fact]
    public async Task A_page_that_cannot_be_read_is_reported_and_the_others_are_imported()
    {
        this.scoresheet.Season(9, ScoresheetPages.SeasonRow(1, "Broken"), ScoresheetPages.SeasonRow(2, "Fine"));
        this.scoresheet.Results(2, ScoresheetPages.ResultRow("1001", "ABEL Anne"));

        var report = await this.ImportAsync([9, 404]);

        Assert.Equal(
            ["season 404: no page", "competition 1: no page"],
            report.Failures.Order().Reverse());
        Assert.Equal(1, report.ResultsCreated);
    }

    [Fact]
    public async Task A_malformed_line_is_rejected_without_writing_anything_for_it()
    {
        this.scoresheet.Season(9, ScoresheetPages.SeasonRow(1, "Coupe"));
        this.scoresheet.Results(
            1,
            ScoresheetPages.ResultRow("1001", "ABEL Anne", bodyWeight: "lourd"),
            ScoresheetPages.ResultRow("1002", "ZED Zoé"));

        var report = await this.ImportAsync([9]);

        Assert.Equal("competition 1, licence \"1001\": body weight: \"lourd\" is not a decimal", Assert.Single(report.Rejections));
        using var context = this.database.CreateContext();
        Assert.Equal([1002], context.Athletes.Select(x => x.LicenceId));
        Assert.Single(context.CompetitionDetails);
    }

    [Fact]
    public async Task Competitions_are_linked_to_known_seasons_and_unknown_ones_are_reported()
    {
        this.database.Seed(new Season { ScoresheetId = 9, Name = "2024-2025" });
        this.scoresheet.Season(9, ScoresheetPages.SeasonRow(1, "Coupe", state: "Open"));
        this.scoresheet.Season(10, ScoresheetPages.SeasonRow(2, "Autre", state: "Open"));

        var report = await this.ImportAsync([9, 10]);

        Assert.Equal("season 10: not in the database, its competitions are left without season", Assert.Single(report.Warnings));
        using var context = this.database.CreateContext();
        Assert.Equal([(1, true), (2, false)], context.Competitions.OrderBy(x => x.ScoresheetId).Select(x => new { x.ScoresheetId, HasSeason = x.SeasonId != null }).AsEnumerable().Select(x => (x.ScoresheetId, x.HasSeason)));
    }

    private async Task<ImportReportDto> ImportAsync(IReadOnlyList<int> seasons, int after = 0)
    {
        var report = new ImportReport();

        // The API's context does not track entities by default: the import must opt in.
        using var context = this.database.CreateReadContext();
        await new ImportSeasonsCommandHandler(context, this.scoresheet)
            .Handle(new ImportSeasonsCommand { Seasons = seasons, After = after, Report = report }, default);
        return report.ToDto();
    }

    /// <summary>Serves the given pages through the real parser; any other page fails as unreachable.</summary>
    private sealed class FakeScoresheet : IScoresheetClient
    {
        private readonly Dictionary<int, string> seasons = [];
        private readonly Dictionary<int, string> results = [];

        public List<int> ResultsRead { get; } = [];

        public void Season(int id, params string[] rows) => this.seasons[id] = ScoresheetPages.Season(rows);

        public void Results(int competitionId, params string[] rows) => this.results[competitionId] = ScoresheetPages.Results(false, rows);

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
}
