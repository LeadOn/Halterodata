// <copyright file="IApplicationDbContext.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.Interfaces;

using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Read access to the database for the Application layer. The API is read-only: writes go through the importer.
/// </summary>
public interface IApplicationDbContext
{
    /// <summary>
    /// Gets the athletes.
    /// </summary>
    DbSet<Athlete> Athletes { get; }

    /// <summary>
    /// Gets the seasons.
    /// </summary>
    DbSet<Season> Seasons { get; }

    /// <summary>
    /// Gets the competitions.
    /// </summary>
    DbSet<Competition> Competitions { get; }

    /// <summary>
    /// Gets the competition results.
    /// </summary>
    DbSet<CompetitionDetail> CompetitionDetails { get; }
}
