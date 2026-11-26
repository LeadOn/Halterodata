// <copyright file="CompetitionQueryExtensions.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Competitions;

using System.Linq.Expressions;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Search, sort and projections shared by the competition queries.
/// </summary>
public static class CompetitionQueryExtensions
{
    /// <summary>
    /// Escape character of the <c>LIKE</c> patterns built by <see cref="ContainsPattern"/>.
    /// </summary>
    internal const string LikeEscapeCharacter = "\\";

    /// <summary>
    /// Gets the projection of a competition into its list DTO.
    /// </summary>
    public static Expression<Func<Competition, CompetitionDto>> ToDto { get; } = competition => new CompetitionDto
    {
        Id = competition.Id,
        ScoresheetId = competition.ScoresheetId,
        SeasonId = competition.SeasonId,
        Name = competition.Name,
        Gender = competition.Gender,
        League = competition.League,
        Type = competition.Type,
        Date = competition.Date,
        State = competition.State,
    };

    /// <summary>
    /// Gets the projection of a result into its DTO.
    /// </summary>
    /// <remarks>
    /// The nested athlete repeats <see cref="Athletes.AthleteProjections.ToSummary"/>: EF Core cannot compose two
    /// expressions. Keep both in step.
    /// </remarks>
    public static Expression<Func<CompetitionDetail, CompetitionDetailDto>> ToDetailDto { get; } = detail => new CompetitionDetailDto
    {
        Club = detail.Club,
        CountryCode = detail.CountryCode,
        BodyWeight = detail.BodyWeight,
        Snatch1 = detail.Snatch1,
        Snatch2 = detail.Snatch2,
        Snatch3 = detail.Snatch3,
        BestSnatch = detail.BestSnatch,
        Cj1 = detail.Cj1,
        Cj2 = detail.Cj2,
        Cj3 = detail.Cj3,
        BestCj = detail.BestCj,
        Total = detail.Total,
        Serie = detail.Serie,
        Category = detail.Category,
        Iwf = detail.Iwf,
        Athlete = new AthleteSummaryDto
        {
            Id = detail.Athlete.Id,
            LicenceId = detail.Athlete.LicenceId,
            FullName = detail.Athlete.FullName,
            BirthYear = detail.Athlete.BirthYear,
            CountryCode = detail.Athlete.CountryCode,
        },
    };

    /// <summary>
    /// Keeps the competitions whose name or league contains the keywords, ignoring case. PostgreSQL compares
    /// case-sensitively, so both sides are lowercased; <c>%</c>, <c>_</c> and <c>\</c> typed by the user are
    /// matched literally.
    /// </summary>
    /// <param name="query">The competitions.</param>
    /// <param name="keywords">The keywords; blank keeps every competition.</param>
    /// <returns>The filtered competitions.</returns>
    public static IQueryable<Competition> WhereMatches(this IQueryable<Competition> query, string? keywords)
    {
        if (string.IsNullOrWhiteSpace(keywords))
        {
            return query;
        }

        var pattern = ContainsPattern(keywords);
        return query.Where(x =>
            EF.Functions.Like(x.Name.ToLower(), pattern, LikeEscapeCharacter)
            || EF.Functions.Like(x.League.ToLower(), pattern, LikeEscapeCharacter));
    }

    /// <summary>
    /// Sorts competitions newest first, the identifier breaking ties so that pagination is stable.
    /// </summary>
    /// <param name="query">The competitions.</param>
    /// <returns>The sorted competitions.</returns>
    public static IOrderedQueryable<Competition> OrderByNewest(this IQueryable<Competition> query)
    {
        return query.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id);
    }

    /// <summary>
    /// Reads one competition and all its results, in import order.
    /// </summary>
    /// <param name="context">Database context.</param>
    /// <param name="predicate">Selects the competition.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The competition, or <c>null</c> when none matches.</returns>
    public static async Task<CompetitionDetailedDto?> GetDetailedAsync(
        this IApplicationDbContext context,
        Expression<Func<Competition, bool>> predicate,
        CancellationToken cancellationToken)
    {
        var competition = await context.Competitions
            .Where(predicate)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);

        if (competition is null)
        {
            return null;
        }

        // Import order is Scoresheet's order; sorting on the identifier keeps it and makes it deterministic.
        var details = await context.CompetitionDetails
            .Where(x => x.CompetitionId == competition.Id)
            .OrderBy(x => x.Id)
            .Select(ToDetailDto)
            .ToListAsync(cancellationToken);

        return new CompetitionDetailedDto(competition, details);
    }

    /// <summary>
    /// Builds a lowercase <c>LIKE</c> pattern matching the keywords anywhere, <c>%</c>, <c>_</c> and <c>\</c> typed
    /// by the user matched literally. Use it with <see cref="LikeEscapeCharacter"/> on a lowercased column.
    /// </summary>
    /// <param name="keywords">The keywords.</param>
    /// <returns>The pattern.</returns>
    internal static string ContainsPattern(string keywords)
    {
        return $"%{EscapeLikePattern(keywords.Trim().ToLowerInvariant())}%";
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace(LikeEscapeCharacter, LikeEscapeCharacter + LikeEscapeCharacter, StringComparison.Ordinal)
            .Replace("%", LikeEscapeCharacter + "%", StringComparison.Ordinal)
            .Replace("_", LikeEscapeCharacter + "_", StringComparison.Ordinal);
    }
}
