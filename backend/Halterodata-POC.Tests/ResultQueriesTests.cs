namespace Halterodata_POC.Tests;

using Halterodata_POC.Application.Athletes.Queries.GetById;
using Halterodata_POC.Application.Athletes.Queries.GetResults;
using Halterodata_POC.Application.Clubs.Queries.GetAll;
using Halterodata_POC.Application.Clubs.Queries.GetByName;
using Halterodata_POC.Application.Rankings;
using Halterodata_POC.Application.Rankings.Queries.Get;
using Halterodata_POC.Application.Results;
using Halterodata_POC.Application.Stats.Queries.Get;
using Halterodata_POC.Domain;

/// <summary>
/// Athlete results, clubs, rankings and site figures, all computed from the results.
/// </summary>
public sealed class ResultQueriesTests : IDisposable
{
    // Scoresheet separates sex and weight class with a non-breaking space.
    private const string Nbsp = " ";

    private readonly TestDatabase database = new();

    public void Dispose() => this.database.Dispose();

    [Theory]
    [InlineData("SEN M 85", "SEN", "M", "85")]
    [InlineData("U15 F 49", "U15", "F", "49")]
    [InlineData("SEN M >110", "SEN", "M", ">110")]
    public void Category_is_split_into_age_group_sex_and_weight(string category, string ageGroup, string sex, string weight)
    {
        Assert.Equal(new CategoryParts(ageGroup, sex, weight), ResultCategory.Parse(category));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Senior -81")]
    [InlineData("SEN X 85")]
    public void Unreadable_category_has_no_parts(string? category)
    {
        Assert.Null(ResultCategory.Parse(category));
    }

    [Fact]
    public void Open_weight_class_sorts_after_its_limit()
    {
        string[] weights = [">110", "60", "110", "85", "+86"];

        Assert.Equal(["60", "85", "+86", "110", ">110"], weights.OrderBy(ResultCategory.WeightOrder));
    }

    [Fact]
    public async Task Athlete_sex_is_read_from_the_most_recent_readable_category()
    {
        var athlete = TestDatabase.Athlete(1);
        var older = TestDatabase.Competition(1, new DateTime(2024, 1, 1));
        var newer = TestDatabase.Competition(2, new DateTime(2025, 1, 1));
        older.Details.Add(new CompetitionDetail { Athlete = athlete, Category = $"SEN F{Nbsp}69" });
        newer.Details.Add(new CompetitionDetail { Athlete = athlete, Category = "Open" });
        this.database.Seed(older, newer);

        using var context = this.database.CreateReadContext();
        var result = await new GetAthleteByIdQueryHandler(context).Handle(new GetAthleteByIdQuery { Id = athlete.Id }, default);

        Assert.Equal("F", result?.Sex);
    }

    [Fact]
    public async Task Athlete_results_are_newest_first_with_season_and_shared_rank()
    {
        var season = new Season { ScoresheetId = 9, Name = "Saison 2025/2026" };
        var athlete = TestDatabase.Athlete(1, "Anne ABEL");
        var rival = TestDatabase.Athlete(2, "Zoé ZED");
        var third = TestDatabase.Athlete(3, "Léa LOU");
        var older = TestDatabase.Competition(1, new DateTime(2025, 10, 1));
        older.Season = season;
        older.Details.Add(new CompetitionDetail { Athlete = athlete, Category = "SEN F 69", BodyWeight = 68m, Total = 180, Snatch1 = 80, Snatch2 = -84 });
        older.Details.Add(new CompetitionDetail { Athlete = rival, Category = "SEN F 69", BodyWeight = 68m, Total = 180 });
        older.Details.Add(new CompetitionDetail { Athlete = third, Category = "SEN F 69", BodyWeight = 68m, Total = 190 });

        // Another category does not count for the rank.
        older.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(4), Category = "SEN F 77", BodyWeight = 75m, Total = 250 });
        var newer = TestDatabase.Competition(2, new DateTime(2026, 2, 1));
        newer.Details.Add(new CompetitionDetail { Athlete = athlete, Category = "SEN F 69" });
        this.database.Seed(older, newer);

        using var context = this.database.CreateReadContext();
        var results = await new GetAthleteResultsQueryHandler(context).Handle(new GetAthleteResultsQuery { AthleteId = athlete.Id }, default);

        Assert.NotNull(results);
        Assert.Equal([newer.Id, older.Id], results.Select(x => x.CompetitionId));
        Assert.Null(results[0].Rank);
        Assert.Null(results[0].Season);
        Assert.Equal(2, results[1].Rank);
        Assert.Equal("Saison 2025/2026", results[1].Season?.Name);
        Assert.Equal(-84, results[1].Snatch2);
    }

    [Fact]
    public async Task Results_of_an_unknown_athlete_are_null()
    {
        using var context = this.database.CreateReadContext();

        Assert.Null(await new GetAthleteResultsQueryHandler(context).Handle(new GetAthleteResultsQuery { AthleteId = 9 }, default));
    }

    [Fact]
    public async Task Clubs_are_listed_by_name_and_searched_ignoring_case()
    {
        var competition = TestDatabase.Competition(1, new DateTime(2025, 10, 1));
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(1), Club = "ASPTT STRASBOURG" });
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(2), Club = "ASPTT STRASBOURG" });
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(3), Club = "AS MULHOUSE" });
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(4) });
        this.database.Seed(competition);

        using var context = this.database.CreateReadContext();
        var handler = new GetAllClubsQueryHandler(context);
        var all = await handler.Handle(new GetAllClubsQuery { Page = 1, PageSize = 10 }, default);
        var found = await handler.Handle(new GetAllClubsQuery { Page = 1, PageSize = 10, Keywords = "strasbourg" }, default);

        Assert.Equal(["AS MULHOUSE", "ASPTT STRASBOURG"], all.Results.Select(x => x.Name));
        Assert.Equal(2, all.Total);
        var club = Assert.Single(found.Results);
        Assert.Equal(2, club.Athletes);
    }

    [Fact]
    public async Task Club_shows_its_latest_season_with_athletes_ranked_by_iwf()
    {
        var oldSeason = new Season { ScoresheetId = 8, Name = "Saison 2024/2025" };
        var newSeason = new Season { ScoresheetId = 9, Name = "Saison 2025/2026" };
        var strong = TestDatabase.Athlete(1, "Bob BAR");
        var weak = TestDatabase.Athlete(2, "Al ALT");
        var past = TestDatabase.Competition(1, new DateTime(2025, 3, 1));
        past.Season = oldSeason;
        past.Details.Add(new CompetitionDetail { Athlete = weak, Club = "HC", BodyWeight = 80m, Iwf = 400m });
        var recent = TestDatabase.Competition(2, new DateTime(2025, 11, 1));
        recent.Season = newSeason;
        recent.Details.Add(new CompetitionDetail { Athlete = weak, Club = "HC", Category = "SEN M 85", BodyWeight = 80m, Iwf = 250m, Total = 200, Snatch1 = 90, Snatch2 = -95, Cj1 = 110 });
        recent.Details.Add(new CompetitionDetail { Athlete = strong, Club = "HC", Category = "SEN M 95", BodyWeight = 92m, Iwf = 300m, Total = 260 });
        recent.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(3), Club = "Other", BodyWeight = 70m, Iwf = 500m });
        this.database.Seed(past, recent);

        using var context = this.database.CreateReadContext();
        var club = await new GetClubByNameQueryHandler(context).Handle(new GetClubByNameQuery { Name = "HC" }, default);

        Assert.NotNull(club);
        Assert.Equal("Saison 2025/2026", club.Season?.Name);
        Assert.Equal(["Saison 2025/2026", "Saison 2024/2025"], club.Seasons.Select(x => x.Name));
        Assert.Equal(["Bob BAR", "Al ALT"], club.Athletes.Select(x => x.Athlete.FullName));
        var weakLine = club.Athletes[1];
        Assert.Equal(250m, weakLine.BestIwf);
        Assert.Equal("M", weakLine.Sex);
        Assert.Equal((2, 3), (weakLine.Success.SnatchMade + weakLine.Success.CjMade, weakLine.Success.SnatchAttempted + weakLine.Success.CjAttempted));
        Assert.Equal(2, Assert.Single(club.Competitions).Athletes);
    }

    [Fact]
    public async Task Unknown_club_is_null()
    {
        using var context = this.database.CreateReadContext();

        Assert.Null(await new GetClubByNameQueryHandler(context).Handle(new GetClubByNameQuery { Name = "Nobody" }, default));
    }

    [Fact]
    public async Task Rankings_keep_each_athlete_best_per_weight_class_lightest_first()
    {
        var season = new Season { ScoresheetId = 9, Name = "Saison 2025/2026" };
        var first = TestDatabase.Competition(1, new DateTime(2025, 10, 1));
        var second = TestDatabase.Competition(2, new DateTime(2025, 12, 1));
        first.Season = season;
        second.Season = season;
        var anne = TestDatabase.Athlete(1, "Anne ABEL");
        var zoe = TestDatabase.Athlete(2, "Zoé ZED");
        var lea = TestDatabase.Athlete(3, "Léa LOU");
        first.Details.Add(new CompetitionDetail { Athlete = anne, Category = $"SEN F{Nbsp}69", BodyWeight = 68m, Total = 170 });
        second.Details.Add(new CompetitionDetail { Athlete = anne, Category = $"SEN F{Nbsp}69", BodyWeight = 68m, Total = 180 });
        second.Details.Add(new CompetitionDetail { Athlete = zoe, Category = $"SEN F{Nbsp}69", BodyWeight = 68m, Total = 180 });
        second.Details.Add(new CompetitionDetail { Athlete = lea, Category = $"SEN F{Nbsp}53", BodyWeight = 52m, Total = 150 });

        // Another sex, another age group and a lifter not weighed in are left out.
        second.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(4), Category = $"SEN M{Nbsp}69", BodyWeight = 68m, Total = 250 });
        second.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(5), Category = $"U20 F{Nbsp}69", BodyWeight = 68m, Total = 200 });
        second.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(6), Category = $"SEN F{Nbsp}69", Total = 300 });
        this.database.Seed(first, second);

        using var context = this.database.CreateReadContext();
        var query = new GetRankingsQuery { Sex = "F", AgeGroup = "SEN", SortBy = RankingSort.Total, Top = 5 };
        var ranking = await new GetRankingsQueryHandler(context).Handle(query, default);

        Assert.Equal("Saison 2025/2026", ranking.Season?.Name);
        Assert.Equal(["53", "69"], ranking.Categories.Select(x => x.Weight));
        var heavy = ranking.Categories[1];
        Assert.Equal(2, heavy.Count);
        Assert.Equal([(1, "Anne ABEL", 180m), (1, "Zoé ZED", 180m)], heavy.Rows.Select(x => (x.Rank, x.Athlete.FullName, x.Value)));
        Assert.Equal(second.Id, heavy.Rows[0].CompetitionId);
    }

    [Fact]
    public async Task Rankings_without_any_season_are_empty()
    {
        using var context = this.database.CreateReadContext();
        var query = new GetRankingsQuery { Sex = "M", AgeGroup = "SEN", SortBy = RankingSort.Iwf, Top = 5 };

        var ranking = await new GetRankingsQueryHandler(context).Handle(query, default);

        Assert.Null(ranking.Season);
        Assert.Empty(ranking.Categories);
        Assert.Equal("iwf", ranking.SortBy);
    }

    [Fact]
    public async Task Site_stats_count_everything_and_score_clubs_on_the_current_season()
    {
        var oldSeason = new Season { ScoresheetId = 8, Name = "Saison 2024/2025" };
        var newSeason = new Season { ScoresheetId = 9, Name = "Saison 2025/2026" };
        var past = TestDatabase.Competition(1, new DateTime(2025, 3, 1));
        past.Season = oldSeason;
        past.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(1), Club = "OLD", BodyWeight = 80m, Iwf = 900m });
        var recent = TestDatabase.Competition(2, new DateTime(2025, 11, 1));
        recent.Season = newSeason;
        recent.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(2), Club = "HC", BodyWeight = 80m, Iwf = 300m, Snatch1 = 100, Snatch2 = -105, Cj1 = 0 });
        recent.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(3), Club = "HC", BodyWeight = 70m, Iwf = 250m });
        recent.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(4), Club = "AS", BodyWeight = 90m, Iwf = 320m });
        this.database.Seed(past, recent);

        using var context = this.database.CreateReadContext();
        var stats = await new GetSiteStatsQueryHandler(context).Handle(new GetSiteStatsQuery(), default);

        Assert.Equal((2, 4, 3, 4), (stats.Competitions, stats.Athletes, stats.Clubs, stats.Results));
        Assert.Equal("Saison 2025/2026", stats.Season?.Name);
        Assert.Equal(["Saison 2024/2025", "Saison 2025/2026"], stats.CompetitionsPerSeason.Select(x => x.Season.Name));
        Assert.Equal((1, 2, 0), (stats.SeasonSuccess.SnatchMade, stats.SeasonSuccess.SnatchAttempted, stats.SeasonSuccess.CjAttempted));
        Assert.Equal([("HC", 550m, 2), ("AS", 320m, 1)], stats.TopClubs.Select(x => (x.Name, x.Score, x.Athletes)));
    }
}
