// <copyright file="AthleteSummaryDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// Identity of an athlete, as listed or nested in a competition result.
/// </summary>
public record AthleteSummaryDto
{
    /// <summary>
    /// Gets the database identifier.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Gets the federation licence number.
    /// </summary>
    public required int LicenceId { get; init; }

    /// <summary>
    /// Gets the full name.
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Gets the birth year, or <c>null</c> when unknown.
    /// </summary>
    public required int? BirthYear { get; init; }

    /// <summary>
    /// Gets the country code.
    /// </summary>
    public required string CountryCode { get; init; }
}
