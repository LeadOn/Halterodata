// <copyright file="DependencyInjection.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.External;

using Halterodata_POC.Common.Interfaces;
using Halterodata_POC.External.Scoresheet;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registration of the clients for third-party sources.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the Scoresheet client.
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/>.</param>
    /// <returns>The same <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddExternal(this IServiceCollection services)
    {
        services.AddHttpClient<IScoresheetClient, ScoresheetClient>(client =>
        {
            client.BaseAddress = ScoresheetClient.BaseAddress;
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Halterodata-importer");
        });

        return services;
    }
}
