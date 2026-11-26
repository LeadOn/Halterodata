// <copyright file="CategoryParts.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Results;

/// <summary>
/// The parts of a Scoresheet category such as <c>SEN M 85</c>.
/// </summary>
/// <param name="AgeGroup">Age group (<c>SEN</c>, <c>U20</c>…).</param>
/// <param name="Sex"><c>M</c> or <c>F</c>.</param>
/// <param name="Weight">Weight class (<c>85</c>, <c>&gt;110</c>).</param>
public sealed record CategoryParts(string AgeGroup, string Sex, string Weight);
