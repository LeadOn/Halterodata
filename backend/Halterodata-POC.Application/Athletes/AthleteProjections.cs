// <copyright file="AthleteProjections.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Athletes;

using System.Linq.Expressions;
using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Domain;

/// <summary>
/// Projections of <see cref="Athlete"/> into DTOs, translated to SQL by EF Core.
/// </summary>
public static class AthleteProjections
{
    /// <summary>
    /// Gets the projection of an athlete into its identity.
    /// </summary>
    public static Expression<Func<Athlete, AthleteSummaryDto>> ToSummary { get; } = athlete => new AthleteSummaryDto
    {
        Id = athlete.Id,
        LicenceId = athlete.LicenceId,
        FullName = athlete.FullName,
        BirthYear = athlete.BirthYear,
        CountryCode = athlete.CountryCode,
    };
}
