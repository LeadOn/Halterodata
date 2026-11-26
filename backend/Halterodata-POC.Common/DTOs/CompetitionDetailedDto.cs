// <copyright file="CompetitionDetailedDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// A competition with all its results.
/// </summary>
public sealed record CompetitionDetailedDto : CompetitionDto
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompetitionDetailedDto"/> class.
    /// </summary>
    /// <param name="competition">The competition.</param>
    /// <param name="details">Its results, in import order.</param>
    [SetsRequiredMembers]
    public CompetitionDetailedDto(CompetitionDto competition, IReadOnlyList<CompetitionDetailDto> details)
        : base(competition)
    {
        this.Details = details;
    }

    /// <summary>
    /// Gets the results, in import order (the order of Scoresheet).
    /// </summary>
    public IReadOnlyList<CompetitionDetailDto> Details { get; init; }
}
