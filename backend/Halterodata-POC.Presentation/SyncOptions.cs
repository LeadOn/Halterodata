// <copyright file="SyncOptions.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

/// <summary>
/// Daily synchronisation with Scoresheet (configuration section <c>Sync</c>).
/// </summary>
public sealed class SyncOptions
{
    /// <summary>
    /// Name of the configuration section.
    /// </summary>
    public const string Section = "Sync";

    /// <summary>
    /// Gets or sets a value indicating whether the synchronisation runs. Off by default: only one instance, in
    /// production, should read Scoresheet every day.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the time of day it runs, in <see cref="TimeZone"/> (<c>HH:mm</c>).
    /// </summary>
    public TimeOnly DailyAt { get; set; } = new(4, 0);

    /// <summary>
    /// Gets or sets the time zone of <see cref="DailyAt"/>, as an IANA identifier.
    /// </summary>
    public string TimeZone { get; set; } = "Europe/Paris";
}
