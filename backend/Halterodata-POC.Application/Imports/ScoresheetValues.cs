// <copyright file="ScoresheetValues.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports;

using System.Globalization;
using Halterodata_POC.Domain;

/// <summary>
/// Parses the values Scoresheet writes. Numbers use the French format (<c>72,50</c>) whatever the machine's
/// culture, and <c>0,00</c> or an empty cell means "no value".
/// </summary>
public static class ScoresheetValues
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    // Month abbreviations of Scoresheet, accents removed: "Jui" is June, "Jul" July.
    private static readonly Dictionary<string, int> FrenchMonths = new()
    {
        ["jan"] = 1, ["fev"] = 2, ["mar"] = 3, ["avr"] = 4, ["mai"] = 5, ["jui"] = 6,
        ["jul"] = 7, ["aou"] = 8, ["sep"] = 9, ["oct"] = 10, ["nov"] = 11, ["dec"] = 12,
    };

    /// <summary>
    /// Parses a required integer.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The integer.</returns>
    /// <exception cref="FormatException">When the cell is not an integer.</exception>
    public static int ParseInt(string value, string column)
    {
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result)
            ? result
            : throw new FormatException($"{column}: \"{value}\" is not an integer");
    }

    /// <summary>
    /// Parses an optional integer, such as an attempt (negative when missed).
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The integer, or <c>null</c> for an empty cell.</returns>
    /// <exception cref="FormatException">When the cell is neither empty nor an integer.</exception>
    public static int? ParseOptionalInt(string value, string column)
    {
        return IsEmpty(value) ? null : ParseInt(value, column);
    }

    /// <summary>
    /// Parses an optional year, such as a birth year.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The year, or <c>null</c> for an empty cell or <c>0</c>.</returns>
    /// <exception cref="FormatException">When the cell is not a year between 1900 and 2100.</exception>
    public static int? ParseOptionalYear(string value, string column)
    {
        var year = ParseOptionalInt(value, column);
        return year switch
        {
            null or 0 => null,
            >= 1900 and <= 2100 => year,
            _ => throw new FormatException($"{column}: \"{value}\" is not a year"),
        };
    }

    /// <summary>
    /// Parses an optional French decimal, such as a body weight.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The decimal, or <c>null</c> for an empty cell.</returns>
    /// <exception cref="FormatException">When the cell is neither empty nor a decimal.</exception>
    public static decimal? ParseOptionalDecimal(string value, string column)
    {
        if (IsEmpty(value))
        {
            return null;
        }

        return decimal.TryParse(value, NumberStyles.Number, French, out var result)
            ? result
            : throw new FormatException($"{column}: \"{value}\" is not a decimal");
    }

    /// <summary>
    /// Returns an optional text.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <returns>The text, or <c>null</c> for an empty cell.</returns>
    public static string? ParseOptionalText(string value)
    {
        return IsEmpty(value) ? null : value;
    }

    /// <summary>
    /// Returns a required text.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The text.</returns>
    /// <exception cref="FormatException">When the cell is empty.</exception>
    public static string ParseText(string value, string column)
    {
        return string.IsNullOrWhiteSpace(value) ? throw new FormatException($"{column}: empty") : value;
    }

    /// <summary>
    /// Parses a date as Scoresheet writes it: <c>Sam. 12 Oct 2024</c>.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <param name="column">Column name, for the error message.</param>
    /// <returns>The date.</returns>
    /// <exception cref="FormatException">When the cell is not such a date.</exception>
    public static DateTime ParseFrenchDate(string value, string column)
    {
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 4
            && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var day)
            && FrenchMonths.TryGetValue(Normalize(parts[2]), out var month)
            && int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var year)
            && year is >= 1 and <= 9999
            && day >= 1 && day <= DateTime.DaysInMonth(year, month))
        {
            return new DateTime(year, month, day);
        }

        throw new FormatException($"{column}: \"{value}\" is not a date such as \"Sam. 12 Oct 2024\"");
    }

    /// <summary>
    /// Parses the gender of a competition.
    /// </summary>
    /// <param name="value">The cell (<c>Masculin</c>, <c>Feminin</c>, <c>Mixte</c>).</param>
    /// <returns>The gender, or <c>null</c> when the value is unknown.</returns>
    public static CompetitionGender? ParseGender(string value)
    {
        return Normalize(value) switch
        {
            "masculin" => CompetitionGender.Male,
            "feminin" => CompetitionGender.Female,
            "mixte" => CompetitionGender.Mixed,
            _ => null,
        };
    }

    /// <summary>
    /// Parses the type of a competition.
    /// </summary>
    /// <param name="value">The cell (<c>Equipes</c> or <c>Individuel</c>).</param>
    /// <returns><c>true</c> for a team competition, <c>false</c> for an individual one, <c>null</c> when unknown.</returns>
    public static bool? ParseIsTeam(string value)
    {
        return Normalize(value) switch
        {
            "equipes" => true,
            "individuel" => false,
            _ => null,
        };
    }

    /// <summary>
    /// Parses the state of a competition: <c>Close</c> is closed, anything else is still open.
    /// </summary>
    /// <param name="value">The cell.</param>
    /// <returns>The state.</returns>
    public static CompetitionState ParseState(string value)
    {
        return Normalize(value) == "close" ? CompetitionState.Closed : CompetitionState.Open;
    }

    /// <summary>
    /// Reads a season name: <c>Saison 2026/2027</c> becomes <c>2026/2027</c>, as the seasons entered by hand.
    /// </summary>
    /// <param name="value">The name as listed by Scoresheet.</param>
    /// <returns>The name without its prefix.</returns>
    /// <exception cref="FormatException">When the name is empty.</exception>
    public static string ParseSeasonName(string value)
    {
        var name = ParseText(value, "season name").Trim();
        const string prefix = "Saison ";
        return name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? name[prefix.Length..].Trim() : name;
    }

    /// <summary>
    /// Turns a Scoresheet name (<c>DUPONT Jean</c>) into first names then last names (<c>Jean DUPONT</c>).
    /// Last names are the words written in capitals.
    /// </summary>
    /// <param name="value">The name as written by Scoresheet.</param>
    /// <returns>The reordered name.</returns>
    public static string ReorderName(string value)
    {
        var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lastNames = words.Where(word => word == word.ToUpperInvariant());
        var firstNames = words.Where(word => word != word.ToUpperInvariant());
        return string.Join(' ', firstNames.Concat(lastNames));
    }

    private static bool IsEmpty(string value)
    {
        return string.IsNullOrWhiteSpace(value) || value == "0,00";
    }

    private static string Normalize(string value)
    {
        // Accents removed so that "Féminin" and "Feminin" match.
        var decomposed = value.Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        return new string(decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
    }
}
