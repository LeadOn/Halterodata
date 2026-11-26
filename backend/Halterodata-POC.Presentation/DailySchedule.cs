// <copyright file="DailySchedule.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

/// <summary>
/// Computes the next run of a daily task.
/// </summary>
public static class DailySchedule
{
    /// <summary>
    /// Gives the next time, strictly after <paramref name="now"/>, at which the local clock of
    /// <paramref name="zone"/> shows <paramref name="at"/>. A time skipped by a daylight saving change moves one
    /// hour later.
    /// </summary>
    /// <param name="now">Current time.</param>
    /// <param name="at">Local time of day.</param>
    /// <param name="zone">Time zone of <paramref name="at"/>.</param>
    /// <returns>The next run.</returns>
    public static DateTimeOffset NextRun(DateTimeOffset now, TimeOnly at, TimeZoneInfo zone)
    {
        var localNow = TimeZoneInfo.ConvertTime(now, zone);
        for (var day = 0; ; day++)
        {
            var local = localNow.Date.AddDays(day).Add(at.ToTimeSpan());
            if (zone.IsInvalidTime(local))
            {
                local = local.AddHours(1);
            }

            var run = new DateTimeOffset(local, zone.GetUtcOffset(local));
            if (run > now)
            {
                return run;
            }
        }
    }
}
