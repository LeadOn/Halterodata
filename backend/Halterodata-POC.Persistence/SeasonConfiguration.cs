// <copyright file="SeasonConfiguration.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Mapping of <see cref="Season"/>.
/// </summary>
public sealed class SeasonConfiguration : IEntityTypeConfiguration<Season>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Season> builder)
    {
        builder.ToTable("season");
        builder.HasKey(e => e.Id).HasName("pk_season");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(e => e.ScoresheetId).HasColumnName("scoresheet_id");
        builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(100);

        builder.HasIndex(e => e.ScoresheetId).IsUnique().HasDatabaseName("ix_season_scoresheet_id");
    }
}
