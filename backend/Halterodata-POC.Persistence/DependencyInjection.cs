// <copyright file="DependencyInjection.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Persistence;

using Halterodata_POC.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registration and configuration of the persistence layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Name of the environment variable holding the PostgreSQL connection string
    /// (<c>Host=…;Port=5432;Database=…;Username=…;Password=…</c>).
    /// </summary>
    public const string ConnectionStringVariable = "DB_CONNECTION_STRING";

    /// <summary>
    /// Registers the database for the API: retries on transient database errors, no change tracking by default
    /// (the import opts in with <c>AsTracking()</c>).
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/>.</param>
    /// <param name="connectionString">PostgreSQL connection string.</param>
    /// <returns>The same <see cref="IServiceCollection"/>.</returns>
    /// <exception cref="InvalidOperationException">When the connection string is missing or blank.</exception>
    public static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString)
    {
        var validConnectionString = RequireConnectionString(connectionString);

        services.AddDbContext<HalterodataContext>(options => options
            .UseNpgsql(validConnectionString, npgsql => npgsql.EnableRetryOnFailure())
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<HalterodataContext>());
        services.AddScoped<IImportDbContext>(provider => provider.GetRequiredService<HalterodataContext>());

        return services;
    }

    /// <summary>
    /// Returns the connection string, or throws a message that says how to provide it.
    /// </summary>
    /// <param name="connectionString">The connection string read from the environment.</param>
    /// <returns>The connection string.</returns>
    /// <exception cref="InvalidOperationException">When the connection string is missing or blank.</exception>
    internal static string RequireConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"The database connection string is missing: set the {ConnectionStringVariable} environment variable.");
        }

        return connectionString;
    }
}
