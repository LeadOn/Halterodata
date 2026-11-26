// <copyright file="GetSiteStatsQuery.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application.Stats.Queries.Get;

using Halterodata_POC.Common.DTOs;
using MediatR;

/// <summary>
/// Requests the figures about the whole database.
/// </summary>
public sealed record GetSiteStatsQuery : IRequest<SiteStatsDto>;
