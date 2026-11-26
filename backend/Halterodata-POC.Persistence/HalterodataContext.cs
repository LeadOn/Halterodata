// <copyright file="HalterodataContext.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// EF Core context of the Halterodata PostgreSQL database. Its configuration (provider, connection string, tracking)
/// comes from the options it is given: see <see cref="DependencyInjection"/>.
/// </summary>
public class HalterodataContext : DbContext, IImportDbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HalterodataContext"/> class.
    /// </summary>
    /// <param name="options">Context options.</param>
    public HalterodataContext(DbContextOptions<HalterodataContext> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    public DbSet<Athlete> Athletes => this.Set<Athlete>();

    /// <inheritdoc />
    public DbSet<Season> Seasons => this.Set<Season>();

    /// <inheritdoc />
    public DbSet<Competition> Competitions => this.Set<Competition>();

    /// <inheritdoc />
    public DbSet<CompetitionDetail> CompetitionDetails => this.Set<CompetitionDetail>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HalterodataContext).Assembly);
    }
}
