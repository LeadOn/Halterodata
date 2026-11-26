// <copyright file="KnownCompetition.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Imports.Commands.SyncCompetitions;

using Halterodata_POC.Domain;

/// <summary>
/// A competition already in the database, as the synchronisation needs it.
/// </summary>
/// <param name="ScoresheetId">Scoresheet identifier.</param>
/// <param name="State">State when last imported.</param>
/// <param name="Date">Date of the competition.</param>
public sealed record KnownCompetition(int ScoresheetId, CompetitionState State, DateTime Date);
