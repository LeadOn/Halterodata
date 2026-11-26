namespace Halterodata_POC.Tests;

using Halterodata_POC.Application.Athletes.Queries.GetAll;
using Halterodata_POC.Application.Athletes.Queries.GetById;
using Halterodata_POC.Domain;

public sealed class AthleteQueriesTests : IDisposable
{
    private readonly TestDatabase database = new();

    public void Dispose() => this.database.Dispose();

    [Fact]
    public async Task Athlete_has_each_best_separately_and_the_last_weighed_in_performance()
    {
        var athlete = TestDatabase.Athlete(1);
        var older = TestDatabase.Competition(1, new DateTime(2024, 1, 1));
        var newer = TestDatabase.Competition(2, new DateTime(2025, 1, 1));
        var newest = TestDatabase.Competition(3, new DateTime(2026, 1, 1));
        older.Details.Add(new CompetitionDetail
        {
            Athlete = athlete, Club = "Old club", BodyWeight = 80m, BestSnatch = 120, BestCj = 140, Total = 260, Iwf = 300.5m,
        });
        newer.Details.Add(new CompetitionDetail
        {
            Athlete = athlete, Club = "New club", BodyWeight = 81m, BestSnatch = 110, BestCj = 155, Total = 265, Iwf = 290m,
            Category = "Senior -81", Serie = "A",
        });

        // Registered but not weighed in: counts for the club, not for the performances.
        newest.Details.Add(new CompetitionDetail { Athlete = athlete, Club = "Newest club", BestSnatch = 999 });
        this.database.Seed(older, newer, newest);

        using var context = this.database.CreateReadContext();
        var result = await new GetAthleteByIdQueryHandler(context).Handle(new GetAthleteByIdQuery { Id = athlete.Id }, default);

        Assert.NotNull(result);
        Assert.Equal("Newest club", result.CurrentClub);
        Assert.Equal(120, result.BestStats.Snatch);
        Assert.Equal(155, result.BestStats.Cj);
        Assert.Equal(265, result.BestStats.Total);
        Assert.Equal(300.5m, result.BestStats.Iwf);
        Assert.Equal(110, result.LastStats.Snatch);
        Assert.Equal(81m, result.LastStats.BodyWeight);
        Assert.Equal("Senior -81", result.LastStats.Category);
    }

    [Fact]
    public async Task Athlete_without_results_has_empty_stats()
    {
        var athlete = TestDatabase.Athlete(1);
        this.database.Seed(athlete);

        using var context = this.database.CreateReadContext();
        var result = await new GetAthleteByIdQueryHandler(context).Handle(new GetAthleteByIdQuery { Id = athlete.Id }, default);

        Assert.NotNull(result);
        Assert.Null(result.CurrentClub);
        Assert.Null(result.BestStats.Total);
        Assert.Null(result.LastStats.Total);
    }

    [Fact]
    public async Task Unknown_athlete_is_null()
    {
        using var context = this.database.CreateReadContext();

        Assert.Null(await new GetAthleteByIdQueryHandler(context).Handle(new GetAthleteByIdQuery { Id = 9 }, default));
    }

    [Fact]
    public async Task Athletes_are_listed_by_name()
    {
        this.database.Seed(TestDatabase.Athlete(1, "Zoé ZED"), TestDatabase.Athlete(2, "Anne ABEL"));

        using var context = this.database.CreateReadContext();
        var result = await new GetAllAthletesQueryHandler(context).Handle(new GetAllAthletesQuery { Page = 1, PageSize = 10 }, default);

        Assert.Equal(["Anne ABEL", "Zoé ZED"], result.Results.Select(x => x.FullName));
    }
}
