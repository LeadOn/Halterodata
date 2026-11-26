namespace Halterodata_POC.Tests;

using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Domain;
using Halterodata_POC.Presentation.Controllers;

/// <summary>
/// The JSON the front-end parses (frontend/app/lib/utils/apiParsers.ts) and the request validation.
/// </summary>
public sealed class ApiContractTests
{
    // ASP.NET Core serialises with the web defaults: camelCase, enums as numbers.
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Detailed_competition_keeps_the_shape_the_front_end_parses()
    {
        var competition = new CompetitionDto
        {
            Id = 1, ScoresheetId = 2, SeasonId = null, Name = "Coupe", Gender = CompetitionGender.Female, League = "IDF",
            Type = true, Date = new DateTime(2025, 3, 15), State = CompetitionState.Closed,
        };
        var detail = new CompetitionDetailDto
        {
            BodyWeight = 58.4m, Snatch1 = -60,
            Athlete = new AthleteSummaryDto { Id = 3, LicenceId = 4, FullName = "Anne ABEL", BirthYear = 1996, CountryCode = "FRA" },
        };

        using var json = JsonDocument.Parse(JsonSerializer.Serialize(new CompetitionDetailedDto(competition, [detail]), Web));
        var root = json.RootElement;

        string[] expected = ["id", "scoresheetId", "seasonId", "name", "gender", "league", "type", "date", "state", "details"];
        Assert.Equal(expected.Order(), root.EnumerateObject().Select(x => x.Name).Order());
        Assert.Equal(1, root.GetProperty("gender").GetInt32());
        Assert.Equal(1, root.GetProperty("state").GetInt32());
        Assert.Equal(JsonValueKind.True, root.GetProperty("type").ValueKind);
        Assert.Equal("2025-03-15T00:00:00", root.GetProperty("date").GetString());

        var row = root.GetProperty("details")[0];
        Assert.Equal(58.4m, row.GetProperty("bodyWeight").GetDecimal());
        Assert.Equal(-60, row.GetProperty("snatch1").GetInt32());
        Assert.Equal(1996, row.GetProperty("athlete").GetProperty("birthYear").GetInt32());
        Assert.Equal(4, row.GetProperty("athlete").GetProperty("licenceId").GetInt32());
    }

    [Fact]
    public void Athlete_always_carries_both_stat_objects()
    {
        var athlete = new AthleteDto(new AthleteSummaryDto { Id = 1, LicenceId = 2, FullName = "A", BirthYear = null, CountryCode = "FRA" });

        using var json = JsonDocument.Parse(JsonSerializer.Serialize(athlete, Web));

        Assert.Equal(JsonValueKind.Object, json.RootElement.GetProperty("lastStats").ValueKind);
        Assert.Equal(JsonValueKind.Object, json.RootElement.GetProperty("bestStats").ValueKind);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("currentClub").ValueKind);
    }

    [Fact]
    public void Paginated_list_uses_the_envelope_the_front_end_parses()
    {
        var page = new ListResultDto<int> { Page = 2, ResultsPerPage = 20, Total = 41, Results = [1] };

        using var json = JsonDocument.Parse(JsonSerializer.Serialize(page, Web));

        Assert.Equal(["page", "resultsPerPage", "total", "results"], json.RootElement.EnumerateObject().Select(x => x.Name));
    }

    [Theory]
    [InlineData(1, 10, null, true)]
    [InlineData(100_000, 100, null, true)]
    [InlineData(0, 10, null, false)]
    [InlineData(-1, 10, null, false)]
    [InlineData(100_001, 10, null, false)]
    [InlineData(1, 0, null, false)]
    [InlineData(1, 101, null, false)]
    [InlineData(1, 10, "x", true)]
    public void Pagination_bounds_are_enforced(int page, int size, string? keywords, bool valid)
    {
        var request = new SearchPageRequest { Page = page, Size = size, Keywords = keywords };

        Assert.Equal(valid, Validator.TryValidateObject(request, new ValidationContext(request), null, validateAllProperties: true));
    }

    [Fact]
    public void Keywords_are_bounded()
    {
        var request = new SearchPageRequest { Keywords = new string('a', SearchPageRequest.MaxKeywordsLength + 1) };

        Assert.False(Validator.TryValidateObject(request, new ValidationContext(request), null, validateAllProperties: true));
    }

    [Fact]
    public void Defaults_are_the_first_page_of_ten()
    {
        var request = new PageRequest();

        Assert.Equal((1, 10), (request.Page, request.Size));
    }
}
