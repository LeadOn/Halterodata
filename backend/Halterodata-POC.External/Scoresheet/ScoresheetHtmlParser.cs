// <copyright file="ScoresheetHtmlParser.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.External.Scoresheet;

using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Halterodata_POC.Common.DTOs;

/// <summary>
/// Extracts competitions and results from Scoresheet's HTML pages.
/// </summary>
public static class ScoresheetHtmlParser
{
    // Cells of a result line, from the licence: licence, name, birth year ("AN"), club, nation, body weight,
    // 3 snatches, best snatch, 3 clean and jerks, best clean and jerk, total, series, category, IWF.
    private const int ResultCellCount = 18;

    /// <summary>
    /// Reads the seasons of the home page: one radio button per season, labelled <c>Saison 2026/2027</c>, whose
    /// identifier is the suffix of <c>season_10</c>.
    /// </summary>
    /// <param name="html">The page.</param>
    /// <returns>The seasons.</returns>
    /// <exception cref="InvalidDataException">When the page lists no season.</exception>
    public static IReadOnlyList<ScoresheetSeasonRow> ParseSeasons(string html)
    {
        const string prefix = "season_";
        using var document = new HtmlParser().ParseDocument(html);
        var seasons = document.QuerySelectorAll("label[for]")
            .Select(label => (For: label.GetAttribute("for") ?? string.Empty, Name: Text(label)))
            .Where(x => x.For.StartsWith(prefix, StringComparison.Ordinal))
            .Select(x => new ScoresheetSeasonRow { Id = x.For[prefix.Length..], Name = x.Name })
            .ToList();

        return seasons.Count > 0 ? seasons : throw new InvalidDataException("No season on the home page.");
    }

    /// <summary>
    /// Reads the competitions of a season page.
    /// </summary>
    /// <param name="html">The page.</param>
    /// <returns>The competitions.</returns>
    /// <exception cref="InvalidDataException">When the page has no competition table.</exception>
    public static IReadOnlyList<ScoresheetCompetitionRow> ParseCompetitions(string html)
    {
        using var document = new HtmlParser().ParseDocument(html);
        var body = document.QuerySelector("tbody")
            ?? throw new InvalidDataException("No competition table on the season page.");

        var competitions = new List<ScoresheetCompetitionRow>();
        foreach (var row in body.QuerySelectorAll("tr"))
        {
            var cells = row.QuerySelectorAll("td").Select(Text).ToList();
            var link = row.QuerySelector("td a")?.GetAttribute("href");
            if (link is null || cells.Count < 6)
            {
                continue;
            }

            competitions.Add(new ScoresheetCompetitionRow
            {
                Id = link.TrimEnd('/').Split('/')[^1],
                Name = cells[0],
                League = cells[1],
                Gender = cells[2],
                Type = cells[3],
                Date = cells[4],
                State = cells[5],
            });
        }

        return competitions;
    }

    /// <summary>
    /// Reads the results of a competition page.
    /// </summary>
    /// <param name="html">The page.</param>
    /// <param name="isTeam">Whether it is a team competition: only its first table holds athletes.</param>
    /// <param name="skippedRows">Number of result lines too short to be read.</param>
    /// <returns>The results; empty when the page has no header or shows a warning (no published results).</returns>
    public static IReadOnlyList<ScoresheetResultRow> ParseResults(string html, bool isTeam, out int skippedRows)
    {
        skippedRows = 0;
        using var document = new HtmlParser().ParseDocument(html);
        if (document.QuerySelector("div.event-header") is null || document.QuerySelector("div.warning") is not null)
        {
            return [];
        }

        var tables = document.QuerySelectorAll("table.event-datatable").AsEnumerable();
        if (isTeam)
        {
            tables = tables.Take(1);
        }

        var results = new List<ScoresheetResultRow>();
        foreach (var table in tables)
        {
            // Some individual tables start with a "TS" column, which shifts every other cell by one.
            var offset = table.QuerySelectorAll("thead th").Any(cell => cell.TextContent.Contains("TS", StringComparison.Ordinal)) ? 1 : 0;

            foreach (var row in table.QuerySelectorAll("tbody tr.row1"))
            {
                var cells = row.QuerySelectorAll("td").Skip(offset).Select(Text).ToList();
                if (cells.Count < ResultCellCount)
                {
                    skippedRows++;
                    continue;
                }

                results.Add(new ScoresheetResultRow
                {
                    Licence = cells[0],
                    Name = cells[1],
                    BirthYear = cells[2],
                    Club = cells[3],
                    Nation = cells[4],
                    BodyWeight = cells[5],
                    Snatches = [cells[6], cells[7], cells[8]],
                    BestSnatch = cells[9],
                    CleanAndJerks = [cells[10], cells[11], cells[12]],
                    BestCleanAndJerk = cells[13],
                    Total = cells[14],
                    Serie = cells[15],
                    Category = cells[16],
                    Iwf = cells[17],
                });
            }
        }

        return results;
    }

    private static string Text(IElement element)
    {
        return element.TextContent.Replace(' ', ' ').Trim();
    }
}
