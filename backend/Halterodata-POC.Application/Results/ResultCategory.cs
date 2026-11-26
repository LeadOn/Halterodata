// <copyright file="ResultCategory.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Results;

using System.Globalization;

/// <summary>
/// Reads the categories written by Scoresheet: age group, sex and weight class, such as <c>SEN M 85</c>.
/// </summary>
public static class ResultCategory
{
    /// <summary>
    /// Splits a category into its parts.
    /// </summary>
    /// <param name="category">The category; Scoresheet separates sex and weight with a non-breaking space.</param>
    /// <returns>The parts, or <c>null</c> when the category does not follow the pattern.</returns>
    public static CategoryParts? Parse(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return null;
        }

        // A null separator splits on every white space, the non-breaking one included.
        var tokens = category.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 3 || tokens[^2] is not ("M" or "F"))
        {
            return null;
        }

        return new CategoryParts(string.Join(' ', tokens[..^2]), tokens[^2], tokens[^1]);
    }

    /// <summary>
    /// Gives the sort key of a weight class: its limit, an open class (<c>&gt;110</c>) just above the limit.
    /// </summary>
    /// <param name="weight">The weight class.</param>
    /// <returns>The sort key; an unreadable class sorts last.</returns>
    public static decimal WeightOrder(string weight)
    {
        var open = weight.StartsWith('>') || weight.StartsWith('+');
        var digits = open ? weight[1..] : weight;
        if (!decimal.TryParse(digits, NumberStyles.Number, CultureInfo.InvariantCulture, out var limit))
        {
            return decimal.MaxValue;
        }

        return open ? limit + 0.5m : limit;
    }
}
