// <copyright file="CompetitionConfiguration.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Mapping of <see cref="Competition"/>.
/// </summary>
public sealed class CompetitionConfiguration : IEntityTypeConfiguration<Competition>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Competition> builder)
    {
        builder.ToTable("competition");
        builder.HasKey(e => e.Id).HasName("pk_competition");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(e => e.ScoresheetId).HasColumnName("scoresheet_id");
        builder.Property(e => e.SeasonId).HasColumnName("season_id");
        builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
        builder.Property(e => e.Gender).HasColumnName("gender").HasConversion<int>();
        builder.Property(e => e.League).HasColumnName("league").HasMaxLength(50);
        builder.Property(e => e.Type).HasColumnName("type");
        builder.Property(e => e.Date).HasColumnName("date").HasColumnType("date");
        builder.Property(e => e.State)
            .HasColumnName("state")
            .HasConversion<int>()
            .HasDefaultValue(CompetitionState.Open);

        // The importer matches competitions on their Scoresheet identifier.
        builder.HasIndex(e => e.ScoresheetId).IsUnique().HasDatabaseName("ix_competition_scoresheet_id");

        // Every list is sorted by date then identifier, newest first, and paginated.
        builder.HasIndex(e => new { e.Date, e.Id }).IsDescending().HasDatabaseName("ix_competition_date_id");
        builder.HasIndex(e => e.SeasonId).HasDatabaseName("ix_competition_season_id");

        builder.HasOne(c => c.Season)
            .WithMany(s => s.Competitions)
            .HasForeignKey(d => d.SeasonId)
            .HasConstraintName("fk_competition_season")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
