// <copyright file="AthleteConfiguration.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Mapping of <see cref="Athlete"/>.
/// </summary>
public sealed class AthleteConfiguration : IEntityTypeConfiguration<Athlete>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Athlete> builder)
    {
        builder.ToTable("athlete");
        builder.HasKey(e => e.Id).HasName("pk_athlete");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(e => e.LicenceId).HasColumnName("licence_id");
        builder.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(100);
        builder.Property(e => e.BirthYear).HasColumnName("birth_year");
        builder.Property(e => e.CountryCode).HasColumnName("country_code").HasMaxLength(5);

        // The importer matches athletes on their licence.
        builder.HasIndex(e => e.LicenceId).IsUnique().HasDatabaseName("ix_athlete_licence_id");
    }
}
