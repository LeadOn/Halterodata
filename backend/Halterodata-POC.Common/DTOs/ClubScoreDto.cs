// <copyright file="ClubScoreDto.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.DTOs;

/// <summary>
/// A club scored by the sum of the best IWF points of its athletes.
/// </summary>
public sealed record ClubScoreDto
{
    /// <summary>
    /// Gets the name of the club.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the sum of the best IWF points of its best athletes.
    /// </summary>
    public required decimal Score { get; init; }

    /// <summary>
    /// Gets the number of athletes counted in the score.
    /// </summary>
    public required int Athletes { get; init; }
}
