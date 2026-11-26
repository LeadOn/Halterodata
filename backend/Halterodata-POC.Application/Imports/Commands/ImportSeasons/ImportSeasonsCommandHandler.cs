// <copyright file="ImportSeasonsCommandHandler.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.ImportSeasons;

using Halterodata_POC.Common.DTOs;
using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles <see cref="ImportSeasonsCommand"/>. Competitions are matched on their Scoresheet identifier, athletes on
/// their licence, results on the competition and the athlete: importing twice updates instead of duplicating.
/// </summary>
/// <remarks>
/// Each season list and each competition's results are saved in their own transaction. A page that cannot be read
/// is reported and skipped; a line that cannot be parsed is rejected before anything is written for it.
/// </remarks>
public sealed class ImportSeasonsCommandHandler : IRequestHandler<ImportSeasonsCommand>
{
    private readonly IImportDbContext context;
    private readonly IScoresheetClient scoresheet;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportSeasonsCommandHandler"/> class.
    /// </summary>
    /// <param name="context">Database context with write access.</param>
    /// <param name="scoresheet">Scoresheet client.</param>
    public ImportSeasonsCommandHandler(IImportDbContext context, IScoresheetClient scoresheet)
    {
        this.context = context;
        this.scoresheet = scoresheet;
    }

    /// <summary>
    /// Runs the import.
    /// </summary>
    /// <param name="request">The command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task completed when every season has been imported.</returns>
    public async Task Handle(ImportSeasonsCommand request, CancellationToken cancellationToken)
    {
        var report = request.Report;
        var seasons = await this.context.Seasons.ToDictionaryAsync(x => x.ScoresheetId, x => x.Id, cancellationToken);
        var competitions = await this.context.Competitions.AsTracking().ToDictionaryAsync(x => x.ScoresheetId, cancellationToken);
        var athletes = await this.context.Athletes.AsTracking().ToDictionaryAsync(x => x.LicenceId, cancellationToken);

        foreach (var seasonId in request.Seasons.Distinct())
        {
            IReadOnlyList<ScoresheetCompetitionRow> rows;
            try
            {
                rows = await this.scoresheet.GetCompetitionsAsync(seasonId, cancellationToken);
            }
            catch (Exception exception) when (IsSourceFailure(exception, cancellationToken))
            {
                report.Fail($"season {seasonId}: {exception.Message}");
                continue;
            }

            int? seasonDbId = seasons.TryGetValue(seasonId, out var knownSeasonId) ? knownSeasonId : null;
            if (seasonDbId is null)
            {
                report.Warn($"season {seasonId}: not in the database, its competitions are left without season");
            }

            var imported = this.UpsertCompetitions(rows, seasonId, seasonDbId, competitions, report);
            await this.context.SaveChangesAsync(cancellationToken);

            var toRead = imported
                .Where(x => x.State == CompetitionState.Closed && x.ScoresheetId > request.After)
                .ToList();
            report.AddCompetitionsToRead(toRead.Count);

            foreach (var competition in toRead)
            {
                await this.ImportResultsAsync(competition, athletes, report, cancellationToken);
                report.CountCompetitionRead();
            }
        }
    }

    /// <summary>
    /// Tells whether an exception means Scoresheet could not be read (network, timeout, unexpected page), as
    /// opposed to a bug or a cancellation asked for.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="cancellationToken">The token of the import.</param>
    /// <returns><c>true</c> for a source failure, to report and skip.</returns>
    internal static bool IsSourceFailure(Exception exception, CancellationToken cancellationToken)
    {
        return exception is HttpRequestException or InvalidDataException
            || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested);
    }

    private static ParsedCompetition ParseCompetition(ScoresheetCompetitionRow row)
    {
        return new ParsedCompetition(
            ScoresheetValues.ParseInt(row.Id, "id"),
            ScoresheetValues.ParseText(row.Name, "name"),
            ScoresheetValues.ParseText(row.League, "league"),
            ScoresheetValues.ParseGender(row.Gender),
            ScoresheetValues.ParseIsTeam(row.Type),
            ScoresheetValues.ParseFrenchDate(row.Date, "date"),
            ScoresheetValues.ParseState(row.State));
    }

    private static ParsedResult ParseResult(ScoresheetResultRow row)
    {
        return new ParsedResult(
            ScoresheetValues.ParseInt(row.Licence, "licence"),
            ScoresheetValues.ReorderName(ScoresheetValues.ParseText(row.Name, "name")),
            ScoresheetValues.ParseOptionalYear(row.BirthYear, "birth year"),
            row.Nation,
            new CompetitionDetail
            {
                Club = ScoresheetValues.ParseOptionalText(row.Club),
                CountryCode = ScoresheetValues.ParseOptionalText(row.Nation),
                BodyWeight = ScoresheetValues.ParseOptionalDecimal(row.BodyWeight, "body weight"),
                Snatch1 = ScoresheetValues.ParseOptionalInt(row.Snatches[0], "snatch 1"),
                Snatch2 = ScoresheetValues.ParseOptionalInt(row.Snatches[1], "snatch 2"),
                Snatch3 = ScoresheetValues.ParseOptionalInt(row.Snatches[2], "snatch 3"),
                BestSnatch = ScoresheetValues.ParseOptionalInt(row.BestSnatch, "best snatch"),
                Cj1 = ScoresheetValues.ParseOptionalInt(row.CleanAndJerks[0], "clean and jerk 1"),
                Cj2 = ScoresheetValues.ParseOptionalInt(row.CleanAndJerks[1], "clean and jerk 2"),
                Cj3 = ScoresheetValues.ParseOptionalInt(row.CleanAndJerks[2], "clean and jerk 3"),
                BestCj = ScoresheetValues.ParseOptionalInt(row.BestCleanAndJerk, "best clean and jerk"),
                Total = ScoresheetValues.ParseOptionalInt(row.Total, "total"),
                Serie = ScoresheetValues.ParseOptionalText(row.Serie),
                Category = ScoresheetValues.ParseOptionalText(row.Category),
                Iwf = ScoresheetValues.ParseOptionalDecimal(row.Iwf, "iwf"),
            });
    }

    private static void CopyValues(CompetitionDetail source, CompetitionDetail target)
    {
        target.Club = source.Club;
        target.CountryCode = source.CountryCode;
        target.BodyWeight = source.BodyWeight;
        target.Snatch1 = source.Snatch1;
        target.Snatch2 = source.Snatch2;
        target.Snatch3 = source.Snatch3;
        target.BestSnatch = source.BestSnatch;
        target.Cj1 = source.Cj1;
        target.Cj2 = source.Cj2;
        target.Cj3 = source.Cj3;
        target.BestCj = source.BestCj;
        target.Total = source.Total;
        target.Serie = source.Serie;
        target.Category = source.Category;
        target.Iwf = source.Iwf;
    }

    private List<Competition> UpsertCompetitions(
        IReadOnlyList<ScoresheetCompetitionRow> rows,
        int seasonId,
        int? seasonDbId,
        Dictionary<int, Competition> competitions,
        ImportReport report)
    {
        var imported = new List<Competition>();
        foreach (var row in rows)
        {
            ParsedCompetition parsed;
            try
            {
                parsed = ParseCompetition(row);
            }
            catch (FormatException exception)
            {
                report.Reject($"season {seasonId}, competition \"{row.Name}\": {exception.Message}");
                continue;
            }

            if (parsed.Gender is null)
            {
                report.Warn($"competition {parsed.ScoresheetId}: unknown gender \"{row.Gender}\", imported as mixed");
            }

            if (parsed.IsTeam is null)
            {
                report.Warn($"competition {parsed.ScoresheetId}: unknown type \"{row.Type}\", imported as individual");
            }

            var created = !competitions.TryGetValue(parsed.ScoresheetId, out var competition);
            if (competition is null)
            {
                competition = new Competition { ScoresheetId = parsed.ScoresheetId, Name = parsed.Name, League = parsed.League };
                this.context.Competitions.Add(competition);
                competitions.Add(parsed.ScoresheetId, competition);
            }

            competition.Name = parsed.Name;
            competition.League = parsed.League;
            competition.Gender = parsed.Gender ?? CompetitionGender.Mixed;
            competition.Type = parsed.IsTeam ?? false;
            competition.Date = parsed.Date;
            competition.State = parsed.State;
            competition.SeasonId = seasonDbId;

            report.CountCompetition(created);
            imported.Add(competition);
        }

        return imported;
    }

    private async Task ImportResultsAsync(
        Competition competition,
        Dictionary<int, Athlete> athletes,
        ImportReport report,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ScoresheetResultRow> rows;
        try
        {
            rows = await this.scoresheet.GetResultsAsync(competition.ScoresheetId, competition.Type, cancellationToken);
        }
        catch (Exception exception) when (IsSourceFailure(exception, cancellationToken))
        {
            report.Fail($"competition {competition.ScoresheetId}: {exception.Message}");
            return;
        }

        var details = await this.context.CompetitionDetails
            .AsTracking()
            .Include(x => x.Athlete)
            .Where(x => x.CompetitionId == competition.Id)
            .ToDictionaryAsync(x => x.Athlete.LicenceId, cancellationToken);

        foreach (var row in rows)
        {
            ParsedResult parsed;
            try
            {
                parsed = ParseResult(row);
            }
            catch (FormatException exception)
            {
                report.Reject($"competition {competition.ScoresheetId}, licence \"{row.Licence}\": {exception.Message}");
                continue;
            }

            var athlete = this.UpsertAthlete(parsed, athletes, report);

            var created = !details.TryGetValue(parsed.Licence, out var detail);
            if (detail is null)
            {
                detail = new CompetitionDetail { Competition = competition, Athlete = athlete };
                this.context.CompetitionDetails.Add(detail);
                details.Add(parsed.Licence, detail);
            }

            CopyValues(parsed.Values, detail);
            report.CountResult(created);
        }

        await this.context.SaveChangesAsync(cancellationToken);
    }

    private Athlete UpsertAthlete(ParsedResult parsed, Dictionary<int, Athlete> athletes, ImportReport report)
    {
        if (!athletes.TryGetValue(parsed.Licence, out var athlete))
        {
            athlete = new Athlete
            {
                LicenceId = parsed.Licence,
                FullName = parsed.FullName,
                BirthYear = parsed.BirthYear,
                CountryCode = parsed.CountryCode,
            };
            this.context.Athletes.Add(athlete);
            athletes.Add(parsed.Licence, athlete);
            report.CountAthleteCreated();
            return athlete;
        }

        // The latest page is the most recent truth: a name or a nationality may have been corrected.
        athlete.FullName = parsed.FullName;
        athlete.BirthYear = parsed.BirthYear ?? athlete.BirthYear;
        if (parsed.CountryCode.Length > 0)
        {
            athlete.CountryCode = parsed.CountryCode;
        }

        return athlete;
    }

    private sealed record ParsedCompetition(
        int ScoresheetId,
        string Name,
        string League,
        CompetitionGender? Gender,
        bool? IsTeam,
        DateTime Date,
        CompetitionState State);

    private sealed record ParsedResult(int Licence, string FullName, int? BirthYear, string CountryCode, CompetitionDetail Values);
}
