namespace Halterodata_POC.Tests;

/// <summary>
/// Minimal Scoresheet pages, shaped like the real ones as far as the parser reads them.
/// </summary>
public static class ScoresheetPages
{
    public static string Home(params (int Id, string Name)[] seasons) =>
        "<html><body><form>"
        + string.Concat(seasons.Select(x => $"<input type=\"radio\" id=\"season_{x.Id}\" name=\"season\"><label for=\"season_{x.Id}\"> {x.Name}</label>"))
        + "<label for=\"search\">Recherche</label></form></body></html>";

    public static string Season(params string[] rows) => $"""
        <html><body><table><thead><tr><th>Compétition</th></tr></thead><tbody>
        {string.Join("\n", rows)}
        <tr><td>Ligne sans lien</td><td></td><td></td><td></td><td></td><td></td><td></td></tr>
        </tbody></table></body></html>
        """;

    public static string SeasonRow(int id, string name, string type = "Individuel", string state = "Close", string date = "Sam. 12 Oct 2024") =>
        $"<tr><td><a href=\"/scoresheet/competition/view/{id}\">{name}</a></td><td>IDF</td><td>Féminin</td><td>{type}</td><td>{date}</td><td>{state}</td><td>Public</td></tr>";

    public static string Results(bool tsColumn, params string[] rows) => $"""
        <html><body>
        <div class="event-header"><h5>Compétition</h5></div>
        <table class="event-datatable">
        <thead><tr>{(tsColumn ? "<th>TS</th>" : string.Empty)}<th>Licence</th><th>Nom</th></tr></thead>
        <tbody>
        {string.Join("\n", rows)}
        <tr class="row2"><td>ignored</td></tr>
        </tbody>
        </table>
        </body></html>
        """;

    public static string ResultRow(string licence, string name, bool tsColumn = false, string bodyWeight = "58,40", string snatch2 = "-63", string birthYear = "1996") =>
        "<tr class=\"row1\">"
        + (tsColumn ? "<td>1</td>" : string.Empty)
        + $"<td>{licence}</td><td>{name}</td><td>{birthYear}</td><td>Club&nbsp;A</td><td>FRA</td><td>{bodyWeight}</td>"
        + $"<td>60</td><td>{snatch2}</td><td>63</td><td>63</td><td>75</td><td>78</td><td>-80</td><td>78</td><td>141</td><td>A</td><td>Senior -59</td><td>201,123</td>"
        + "</tr>";

    public const string NoResults = """<html><body><div class="event-header"><h5>C</h5></div><div class="warning">Pas de résultats</div></body></html>""";
}
