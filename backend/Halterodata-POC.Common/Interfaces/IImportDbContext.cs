// <copyright file="IImportDbContext.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Common.Interfaces;

/// <summary>
/// Write access to the database, for the Scoresheet import only. The context does not track entities by default:
/// queries whose results are modified must call <c>AsTracking()</c>.
/// </summary>
public interface IImportDbContext : IApplicationDbContext
{
    /// <summary>
    /// Saves the pending changes in one transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of rows written.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
