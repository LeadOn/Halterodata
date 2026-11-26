namespace Halterodata_POC.Tests;

using Halterodata_POC.Application.Imports;
using Halterodata_POC.Application.Imports.Commands.SyncCompetitions;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Domain;
using Halterodata_POC.External.Scoresheet;
using Halterodata_POC.Presentation;

/// <summary>
/// Daily synchronisation: season discovery, where each season starts, and its schedule.
/// </summary>
public sealed class SyncCompetitionsTests : IDisposable
{
    private static readonly DateTime Today = new(2024, 11, 1);

    private readonly TestDatabase database = new();
    private readonly FakeScoresheet scoresheet = new();

    public void Dispose() => this.database.Dispose();

    [Fact]
    public void Home_page_lists_the_seasons_and_their_identifiers()
    {
        var seasons = ScoresheetHtmlParser.ParseSeasons(ScoresheetPages.Home((9, "Saison 2025/2026"), (10, "Saison 2026/2027")));

        Assert.Equal([("9", "Saison 2025/2026"), ("10", "Saison 2026/2027")], seasons.Select(x => (x.Id, x.Name)));
        Assert.Throws<InvalidDataException>(() => ScoresheetHtmlParser.ParseSeasons("<html><body></body></html>"));
    }

    [Fact]
    public void Season_name_loses_its_prefix()
    {
        Assert.Equal("2026/2027", ScoresheetValues.ParseSeasonName(" Saison 2026/2027 "));
        Assert.Equal("Hors saison", ScoresheetValues.ParseSeasonName("Hors saison"));
    }

    [Fact]
    public void Start_is_just_before_the_oldest_recent_open_competition()
    {
        KnownCompetition[] competitions =
        [
            new(5, CompetitionState.Open, Today.AddDays(-90)),
            new(10, CompetitionState.Closed, Today.AddDays(-20)),
            new(20, CompetitionState.Open, Today.AddDays(-10)),
            new(30, CompetitionState.Open, Today.AddDays(5)),
            new(40, CompetitionState.Closed, Today),
        ];

        var start = SyncStart.Compute(competitions, Today, 30);

        Assert.Equal(19, start.After);
        Assert.Equal([5], start.Stale);
    }

    [Fact]
    public void Without_open_competition_the_start_is_the_newest_known_one()
    {
        KnownCompetition[] competitions = [new(10, CompetitionState.Closed, Today), new(40, CompetitionState.Closed, Today)];

        Assert.Equal(40, SyncStart.Compute(competitions, Today, 30).After);
        Assert.Equal(0, SyncStart.Compute([], Today, 30).After);
    }

    [Fact]
    public async Task Sync_creates_missing_seasons_and_reads_from_the_oldest_open_competition()
    {
        var season = new Season { ScoresheetId = 10, Name = "2026/2027" };
        var closedLongAgo = TestDatabase.Competition(10, Today.AddDays(-20));
        var stillOpen = TestDatabase.Competition(20, Today.AddDays(-10));
        stillOpen.State = CompetitionState.Open;
        var closed = TestDatabase.Competition(30, Today.AddDays(-5));
        foreach (var competition in new[] { closedLongAgo, stillOpen, closed })
        {
            competition.Season = season;
        }

        this.database.Seed(closedLongAgo, stillOpen, closed);
        this.scoresheet.Home((9, "Saison 2025/2026"), (10, "Saison 2026/2027"));
        this.scoresheet.Season(
            10,
            ScoresheetPages.SeasonRow(10, "Old"),
            ScoresheetPages.SeasonRow(20, "Now closed"),
            ScoresheetPages.SeasonRow(30, "Closed"),
            ScoresheetPages.SeasonRow(40, "New"),
            ScoresheetPages.SeasonRow(50, "Upcoming", state: "Ouverte"));
        foreach (var id in new[] { 20, 30, 40 })
        {
            this.scoresheet.Results(id, ScoresheetPages.ResultRow("1001", "ABEL Anne"));
        }

        var report = await this.SyncAsync();

        // Season 9 has no open competition here: it is created, not read.
        Assert.Equal([20, 30, 40], this.scoresheet.ResultsRead);
        Assert.Equal(1, report.SeasonsCreated);
        Assert.Equal(["season 10: competitions after 19"], report.Steps);
        Assert.Empty(report.Failures);
        using var context = this.database.CreateContext();
        Assert.Equal(["2025/2026", "2026/2027"], context.Seasons.OrderBy(x => x.ScoresheetId).Select(x => x.Name));
    }

    [Fact]
    public async Task Sync_also_reads_an_older_season_that_still_has_a_recent_open_competition()
    {
        var previous = new Season { ScoresheetId = 9, Name = "2025/2026" };
        var open = TestDatabase.Competition(15, Today.AddDays(-3));
        open.State = CompetitionState.Open;
        open.Season = previous;
        var forgotten = TestDatabase.Competition(16, Today.AddDays(-200));
        forgotten.State = CompetitionState.Open;
        forgotten.Season = new Season { ScoresheetId = 8, Name = "2024/2025" };
        this.database.Seed(open, forgotten);
        this.scoresheet.Home((8, "Saison 2024/2025"), (9, "Saison 2025/2026"), (10, "Saison 2026/2027"));
        this.scoresheet.Season(9, ScoresheetPages.SeasonRow(15, "Closed at last"));
        this.scoresheet.Season(10, ScoresheetPages.SeasonRow(60, "First of the season", state: "Ouverte"));
        this.scoresheet.Results(15, ScoresheetPages.ResultRow("1001", "ABEL Anne"));

        var report = await this.SyncAsync();

        Assert.Equal([15], this.scoresheet.ResultsRead);
        Assert.Equal(["season 9: competitions after 14", "season 10: competitions after 0"], report.Steps);
        Assert.Empty(report.Failures);
    }

    [Fact]
    public async Task Sync_stops_when_the_season_list_cannot_be_read()
    {
        var report = await this.SyncAsync();

        Assert.Single(report.Failures);
        Assert.Empty(report.Steps);
        Assert.Empty(this.scoresheet.ResultsRead);
    }

    [Theory]
    [InlineData("2026-11-26T02:00:00Z", "2026-11-26T03:00:00Z")]
    [InlineData("2026-11-26T03:00:00Z", "2026-11-27T03:00:00Z")]
    [InlineData("2026-07-01T05:00:00Z", "2026-07-02T02:00:00Z")]
    public void Next_run_is_the_next_local_time_of_day(string now, string expected)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");

        var next = DailySchedule.NextRun(DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture), new TimeOnly(4, 0), zone);

        Assert.Equal(DateTimeOffset.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), next);
    }

    [Fact]
    public void A_time_skipped_by_daylight_saving_moves_one_hour_later()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");

        // On 28 March 2027 the clocks jump from 02:00 to 03:00.
        var next = DailySchedule.NextRun(new DateTimeOffset(2027, 3, 28, 0, 0, 0, TimeSpan.Zero), new TimeOnly(2, 30), zone);

        Assert.Equal(new DateTimeOffset(2027, 3, 28, 3, 30, 0, TimeSpan.FromHours(2)), next);
    }

    [Fact]
    public void Sync_goes_through_the_import_queue()
    {
        var jobs = new ImportJobs();
        var sync = ImportJob.ForSync(DateTimeOffset.UnixEpoch);

        Assert.True(jobs.TryEnqueue(sync));
        Assert.False(jobs.TryEnqueue(new ImportJob([9], 0, DateTimeOffset.UnixEpoch)));
        Assert.Equal("Sync", sync.ToDto().Kind);
    }

    private async Task<ImportReportDto> SyncAsync()
    {
        var report = new ImportReport();
        using var context = this.database.CreateReadContext();
        await new SyncCompetitionsCommandHandler(context, this.scoresheet, new FixedClock(Today))
            .Handle(new SyncCompetitionsCommand { Report = report }, default);
        return report.ToDto();
    }

    private sealed class FixedClock(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow, TimeSpan.Zero);
    }
}
