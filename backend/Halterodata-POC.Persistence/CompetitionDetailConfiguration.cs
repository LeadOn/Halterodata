// <copyright file="CompetitionDetailConfiguration.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Mapping of <see cref="CompetitionDetail"/>.
/// </summary>
public sealed class CompetitionDetailConfiguration : IEntityTypeConfiguration<CompetitionDetail>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CompetitionDetail> builder)
    {
        builder.ToTable("competition_detail");
        builder.HasKey(e => e.Id).HasName("pk_competition_detail");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(e => e.CompetitionId).HasColumnName("competition_id");
        builder.Property(e => e.AthleteId).HasColumnName("athlete_id");
        builder.Property(e => e.Club).HasColumnName("club").HasMaxLength(255);
        builder.Property(e => e.CountryCode).HasColumnName("country_code").HasMaxLength(5);
        builder.Property(e => e.BodyWeight).HasColumnName("body_weight").HasPrecision(6, 2);
        builder.Property(e => e.Snatch1).HasColumnName("snatch_1");
        builder.Property(e => e.Snatch2).HasColumnName("snatch_2");
        builder.Property(e => e.Snatch3).HasColumnName("snatch_3");
        builder.Property(e => e.BestSnatch).HasColumnName("best_snatch");
        builder.Property(e => e.Cj1).HasColumnName("cj_1");
        builder.Property(e => e.Cj2).HasColumnName("cj_2");
        builder.Property(e => e.Cj3).HasColumnName("cj_3");
        builder.Property(e => e.BestCj).HasColumnName("best_cj");
        builder.Property(e => e.Total).HasColumnName("total");
        builder.Property(e => e.Serie).HasColumnName("serie").HasMaxLength(100);
        builder.Property(e => e.Category).HasColumnName("category").HasMaxLength(100);
        builder.Property(e => e.Iwf).HasColumnName("iwf").HasPrecision(7, 3);

        // An athlete has one result per competition: the importer matches results on this pair.
        builder.HasIndex(e => new { e.CompetitionId, e.AthleteId })
            .IsUnique()
            .HasDatabaseName("ix_competition_detail_competition_id_athlete_id");
        builder.HasIndex(e => e.AthleteId).HasDatabaseName("ix_competition_detail_athlete_id");

        builder.HasOne(d => d.Competition)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.CompetitionId)
            .HasConstraintName("fk_competition_detail_competition");

        builder.HasOne(d => d.Athlete)
            .WithMany(p => p.CompetitionDetails)
            .HasForeignKey(d => d.AthleteId)
            .HasConstraintName("fk_competition_detail_athlete");
    }
}
