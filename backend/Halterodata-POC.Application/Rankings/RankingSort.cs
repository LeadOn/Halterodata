// <copyright file="RankingSort.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Rankings;

/// <summary>
/// The value a ranking sorts on.
/// </summary>
public enum RankingSort
{
    /// <summary>
    /// Total, in kilograms.
    /// </summary>
    Total,

    /// <summary>
    /// IWF points.
    /// </summary>
    Iwf,

    /// <summary>
    /// Best snatch, in kilograms.
    /// </summary>
    Snatch,

    /// <summary>
    /// Best clean and jerk, in kilograms.
    /// </summary>
    Cj,
}
