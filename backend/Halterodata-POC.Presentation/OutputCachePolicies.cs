// <copyright file="OutputCachePolicies.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

/// <summary>
/// Names of the output cache policies.
/// </summary>
public static class OutputCachePolicies
{
    /// <summary>
    /// Data read from the database. It only changes when an import runs, which empties it.
    /// </summary>
    public const string Data = "Data";

    /// <summary>
    /// Tag of every cached data response, evicted after an import.
    /// </summary>
    public const string DataTag = "data";
}
