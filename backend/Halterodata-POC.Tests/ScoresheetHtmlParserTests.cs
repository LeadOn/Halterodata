namespace Halterodata_POC.Tests;

using Halterodata_POC.External.Scoresheet;

public sealed class ScoresheetHtmlParserTests
{
    [Fact]
    public void Season_page_lists_competitions_with_their_link_identifier()
    {
        var html = ScoresheetPages.Season(ScoresheetPages.SeasonRow(12045, "Coupe de France"));

        var competition = Assert.Single(ScoresheetHtmlParser.ParseCompetitions(html));

        Assert.Equal("12045", competition.Id);
        Assert.Equal("Coupe de France", competition.Name);
        Assert.Equal("Féminin", competition.Gender);
        Assert.Equal("Sam. 12 Oct 2024", competition.Date);
        Assert.Equal("Close", competition.State);
    }

    [Fact]
    public void Season_page_without_table_is_refused()
    {
        Assert.Throws<InvalidDataException>(() => ScoresheetHtmlParser.ParseCompetitions("<html><body>Maintenance</body></html>"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Results_are_read_with_or_without_the_ts_column(bool tsColumn)
    {
        var html = ScoresheetPages.Results(tsColumn, ScoresheetPages.ResultRow("1001", "ABEL Anne", tsColumn));

        var result = Assert.Single(ScoresheetHtmlParser.ParseResults(html, isTeam: false, out var skipped));

        Assert.Equal(0, skipped);
        Assert.Equal("1001", result.Licence);
        Assert.Equal("ABEL Anne", result.Name);
        Assert.Equal("1996", result.BirthYear);
        Assert.Equal("Club A", result.Club);
        Assert.Equal("58,40", result.BodyWeight);
        Assert.Equal(["60", "-63", "63"], result.Snatches);
        Assert.Equal("141", result.Total);
        Assert.Equal("201,123", result.Iwf);
    }

    [Fact]
    public void Short_result_lines_are_counted_as_skipped()
    {
        var html = ScoresheetPages.Results(false, "<tr class=\"row1\"><td>1001</td><td>ABEL Anne</td></tr>");

        Assert.Empty(ScoresheetHtmlParser.ParseResults(html, isTeam: false, out var skipped));
        Assert.Equal(1, skipped);
    }

    [Fact]
    public void A_page_with_a_warning_has_no_results()
    {
        Assert.Empty(ScoresheetHtmlParser.ParseResults(ScoresheetPages.NoResults, isTeam: false, out _));
    }

    [Fact]
    public void A_team_page_only_reads_its_first_table()
    {
        var first = ScoresheetPages.Results(false, ScoresheetPages.ResultRow("1001", "ABEL Anne"));
        var second = ScoresheetPages.Results(false, ScoresheetPages.ResultRow("1002", "ZED Zoé"));
        var html = first.Replace("</body></html>", second[(second.IndexOf("<table", StringComparison.Ordinal))..], StringComparison.Ordinal);

        Assert.Single(ScoresheetHtmlParser.ParseResults(html, isTeam: true, out _));
        Assert.Equal(2, ScoresheetHtmlParser.ParseResults(html, isTeam: false, out _).Count);
    }
}
