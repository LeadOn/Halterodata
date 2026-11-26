namespace Halterodata_POC.Tests;

using System.Globalization;
using Halterodata_POC.Domain;
using Halterodata_POC.Application.Imports;

public sealed class ScoresheetValuesTests
{
    [Fact]
    public void French_decimals_are_read_whatever_the_machine_culture()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            // In en-US, "72,50" would be read as 7250 by a culture-dependent parse.
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            Assert.Equal(72.50m, ScoresheetValues.ParseOptionalDecimal("72,50", "pc"));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("0,00")]
    public void Empty_cells_are_no_value(string cell)
    {
        Assert.Null(ScoresheetValues.ParseOptionalDecimal(cell, "pc"));
        Assert.Null(ScoresheetValues.ParseOptionalInt(cell, "1_1"));
        Assert.Null(ScoresheetValues.ParseOptionalText(cell));
    }

    [Fact]
    public void A_missed_attempt_stays_negative()
    {
        Assert.Equal(-120, ScoresheetValues.ParseOptionalInt("-120", "1_1"));
    }

    [Fact]
    public void A_malformed_number_is_refused()
    {
        var exception = Assert.Throws<FormatException>(() => ScoresheetValues.ParseOptionalInt("12a", "1_1"));
        Assert.Contains("1_1", exception.Message);
    }

    [Theory]
    [InlineData("Masculin", CompetitionGender.Male)]
    [InlineData("Féminin", CompetitionGender.Female)]
    [InlineData("feminin", CompetitionGender.Female)]
    [InlineData("Mixte", CompetitionGender.Mixed)]
    [InlineData("Autre", null)]
    public void Genders_are_recognised_with_or_without_accents(string cell, CompetitionGender? expected)
    {
        Assert.Equal(expected, ScoresheetValues.ParseGender(cell));
    }

    [Theory]
    [InlineData("Sam. 12 Oct 2024", 2024, 10, 12)]
    [InlineData("Dim. 2 Fév 2025", 2025, 2, 2)]
    [InlineData("Sam. 14 Jui 2025", 2025, 6, 14)]
    [InlineData("Sam. 5 Jul 2025", 2025, 7, 5)]
    [InlineData("Lun. 25 Aoû 2025", 2025, 8, 25)]
    [InlineData("Sam. 13 Déc 2025", 2025, 12, 13)]
    public void French_dates_are_read(string cell, int year, int month, int day)
    {
        Assert.Equal(new DateTime(year, month, day), ScoresheetValues.ParseFrenchDate(cell, "date"));
    }

    [Theory]
    [InlineData("2006", 2006)]
    [InlineData("", null)]
    [InlineData("0", null)]
    public void Birth_years_are_read(string cell, int? expected)
    {
        Assert.Equal(expected, ScoresheetValues.ParseOptionalYear(cell, "birth year"));
    }

    [Theory]
    [InlineData("06")]
    [InlineData("3006")]
    public void Implausible_birth_years_are_refused(string cell)
    {
        Assert.Throws<FormatException>(() => ScoresheetValues.ParseOptionalYear(cell, "birth year"));
    }

    [Theory]
    [InlineData("2024-10-12")]
    [InlineData("Sam. 31 Fév 2025")]
    [InlineData("Sam. 12 Foo 2024")]
    public void Malformed_dates_are_refused(string cell)
    {
        Assert.Throws<FormatException>(() => ScoresheetValues.ParseFrenchDate(cell, "date"));
    }

    [Fact]
    public void Names_put_first_names_before_capitalised_last_names()
    {
        Assert.Equal("Jean Pierre DE LA TOUR", ScoresheetValues.ReorderName("DE LA TOUR Jean Pierre"));
    }
}
