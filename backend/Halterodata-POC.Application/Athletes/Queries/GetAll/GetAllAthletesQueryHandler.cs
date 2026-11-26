// <copyright file="GetAllAthletesQueryHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes.Queries.GetAll;

using System.Globalization;
using Halterodata_POC.Application.Competitions;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="GetAllAthletesQuery"/>.
/// </summary>
public sealed class GetAllAthletesQueryHandler : IRequestHandler<GetAllAthletesQuery, ListResultDto<AthleteListItemDto>>
{
    private readonly IApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetAllAthletesQueryHandler"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public GetAllAthletesQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Returns one page of athletes, sorted by name then identifier.
    /// </summary>
    /// <param name="request">The query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<ListResultDto<AthleteListItemDto>> Handle(GetAllAthletesQuery request, CancellationToken cancellationToken)
    {
        return WhereMatches(this.context.Athletes, request.Keywords)
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.Id)
            .Select(x => new AthleteListItemDto
            {
                Id = x.Id,
                LicenceId = x.LicenceId,
                FullName = x.FullName,
                BirthYear = x.BirthYear,
                CountryCode = x.CountryCode,
                CurrentClub = x.CompetitionDetails
                    .OrderByDescending(d => d.Competition.Date)
                    .ThenByDescending(d => d.Id)
                    .Select(d => d.Club)
                    .FirstOrDefault(),
            })
            .ToPageAsync(request.Page, request.PageSize, cancellationToken);
    }

    /// <summary>
    /// Keeps the athletes whose name holds every word of the keywords, in any order and ignoring case (Scoresheet
    /// writes both « Bastien BONNAMANT » and « BONNAMANT Bastien »), or whose licence is the keywords.
    /// </summary>
    private static IQueryable<Athlete> WhereMatches(IQueryable<Athlete> athletes, string? keywords)
    {
        if (string.IsNullOrWhiteSpace(keywords))
        {
            return athletes;
        }

        var trimmed = keywords.Trim();
        if (int.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out var licence))
        {
            return athletes.Where(x => x.LicenceId == licence);
        }

        foreach (var word in trimmed.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var pattern = CompetitionQueryExtensions.ContainsPattern(word);
            athletes = athletes.Where(x =>
                EF.Functions.Like(x.FullName.ToLower(), pattern, CompetitionQueryExtensions.LikeEscapeCharacter));
        }

        return athletes;
    }
}
