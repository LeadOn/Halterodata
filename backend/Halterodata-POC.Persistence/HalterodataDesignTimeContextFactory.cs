// <copyright file="HalterodataDesignTimeContextFactory.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Creates the context for the <c>dotnet ef</c> tools, from the <c>DB_CONNECTION_STRING</c> environment variable.
/// </summary>
public sealed class HalterodataDesignTimeContextFactory : IDesignTimeDbContextFactory<HalterodataContext>
{
    /// <inheritdoc />
    public HalterodataContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(DependencyInjection.ConnectionStringVariable);
        var options = new DbContextOptionsBuilder<HalterodataContext>()
            .UseNpgsql(DependencyInjection.RequireConnectionString(connectionString))
            .Options;
        return new HalterodataContext(options);
    }
}
