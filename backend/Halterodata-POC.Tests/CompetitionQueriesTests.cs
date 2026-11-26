namespace Halterodata_POC.Tests;

using Halterodata_POC.Application.Competitions.Queries.GetAll;
using Halterodata_POC.Application.Competitions.Queries.GetByAthleteId;
using Halterodata_POC.Application.Competitions.Queries.GetById;
using Halterodata_POC.Application.Competitions.Queries.GetByScoresheetId;
using Halterodata_POC.Domain;

public sealed class CompetitionQueriesTests : IDisposable
{
    private static readonly DateTime Day = new(2025, 3, 15);
    private readonly TestDatabase database = new();

    public void Dispose() => this.database.Dispose();

    [Fact]
    public async Task List_is_newest_first_and_breaks_date_ties_on_the_identifier()
    {
        // Three competitions on the same day: only the identifier can order them.
        this.database.Seed(
            TestDatabase.Competition(1, Day),
            TestDatabase.Competition(2, Day.AddDays(1)),
            TestDatabase.Competition(3, Day),
            TestDatabase.Competition(4, Day));

        using var context = this.database.CreateReadContext();
        var handler = new GetAllCompetitionsQueryHandler(context);

        var first = await handler.Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 2 }, default);
        var second = await handler.Handle(new GetAllCompetitionsQuery { Page = 2, PageSize = 2 }, default);

        Assert.Equal(4, first.Total);
        Assert.Equal([2, 4], first.Results.Select(x => x.ScoresheetId));
        Assert.Equal([3, 1], second.Results.Select(x => x.ScoresheetId));
    }

    [Fact]
    public async Task Search_matches_the_name_or_the_league_and_ignores_surrounding_spaces()
    {
        this.database.Seed(
            TestDatabase.Competition(1, Day, name: "Coupe de France", league: "IDF"),
            TestDatabase.Competition(2, Day, name: "Régional", league: "Bretagne"),
            TestDatabase.Competition(3, Day, name: "Interclubs", league: "Occitanie"));

        using var context = this.database.CreateReadContext();
        var handler = new GetAllCompetitionsQueryHandler(context);

        var byName = await handler.Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 10, Keywords = " France " }, default);
        var byLeague = await handler.Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 10, Keywords = "Bretagne" }, default);
        var blank = await handler.Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 10, Keywords = "  " }, default);

        Assert.Equal([1], byName.Results.Select(x => x.ScoresheetId));
        Assert.Equal([2], byLeague.Results.Select(x => x.ScoresheetId));
        Assert.Equal(3, blank.Total);
    }

    [Fact]
    public async Task Search_ignores_case()
    {
        this.database.Seed(TestDatabase.Competition(1, Day, name: "Coupe de France"));

        using var context = this.database.CreateReadContext();
        var result = await new GetAllCompetitionsQueryHandler(context)
            .Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 10, Keywords = "COUPE DE france" }, default);

        Assert.Equal([1], result.Results.Select(x => x.ScoresheetId));
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("100%")]
    public async Task Search_matches_wildcards_literally(string keywords)
    {
        this.database.Seed(
            TestDatabase.Competition(1, Day, name: "Défi 100% féminin"),
            TestDatabase.Competition(2, Day, name: "Coupe"));

        using var context = this.database.CreateReadContext();
        var result = await new GetAllCompetitionsQueryHandler(context)
            .Handle(new GetAllCompetitionsQuery { Page = 1, PageSize = 10, Keywords = keywords }, default);

        Assert.Equal(keywords == "_" ? [] : [1], result.Results.Select(x => x.ScoresheetId));
    }

    [Fact]
    public async Task Competitions_of_an_athlete_are_null_for_an_unknown_athlete()
    {
        using var context = this.database.CreateReadContext();
        var handler = new GetCompetitionsByAthleteIdQueryHandler(context);

        var result = await handler.Handle(new GetCompetitionsByAthleteIdQuery { AthleteId = 42, Page = 1, PageSize = 10 }, default);

        Assert.Null(result);
    }

    [Fact]
    public async Task Competitions_of_an_athlete_only_list_theirs()
    {
        var athlete = TestDatabase.Athlete(100);
        var other = TestDatabase.Athlete(200);
        var theirs = TestDatabase.Competition(1, Day);
        var notTheirs = TestDatabase.Competition(2, Day);
        theirs.Details.Add(new CompetitionDetail { Athlete = athlete });
        notTheirs.Details.Add(new CompetitionDetail { Athlete = other });
        this.database.Seed(theirs, notTheirs);

        using var context = this.database.CreateReadContext();
        var handler = new GetCompetitionsByAthleteIdQueryHandler(context);

        var result = await handler.Handle(new GetCompetitionsByAthleteIdQuery { AthleteId = athlete.Id, Page = 1, PageSize = 10 }, default);

        Assert.NotNull(result);
        Assert.Equal([1], result.Results.Select(x => x.ScoresheetId));
    }

    [Fact]
    public async Task Detail_lists_results_in_import_order_with_their_athlete()
    {
        var competition = TestDatabase.Competition(7, Day);
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(1, "Zoé ZED"), Total = 150, BodyWeight = 58.4m });
        competition.Details.Add(new CompetitionDetail { Athlete = TestDatabase.Athlete(2, "Anne ABEL"), Total = 170 });
        this.database.Seed(competition);

        using var context = this.database.CreateReadContext();
        var byId = await new GetCompetitionByIdQueryHandler(context)
            .Handle(new GetCompetitionByIdQuery { Id = competition.Id }, default);
        var byScoresheetId = await new GetCompetitionByScoresheetIdQueryHandler(context)
            .Handle(new GetCompetitionByScoresheetIdQuery { ScoresheetId = 7 }, default);

        Assert.NotNull(byId);
        Assert.NotNull(byScoresheetId);
        Assert.Equal(["Zoé ZED", "Anne ABEL"], byId.Details.Select(x => x.Athlete.FullName));
        Assert.Equal(58.4m, byId.Details[0].BodyWeight);
        Assert.Null(byId.Details[0].Athlete.BirthYear);
        Assert.Equal(byId, byScoresheetId with { Details = byId.Details });
    }

    [Fact]
    public async Task Detail_is_null_for_an_unknown_competition()
    {
        using var context = this.database.CreateReadContext();

        var result = await new GetCompetitionByIdQueryHandler(context).Handle(new GetCompetitionByIdQuery { Id = 1 }, default);

        Assert.Null(result);
    }
}
