// <copyright file="DependencyInjection.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Application;

using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Provides dependency injection registration helpers for the Application layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds all Application dependency injections.
    /// </summary>
    /// <param name="services">IServiceCollection object.</param>
    /// <returns>IServiceCollection.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });
        return services;
    }
}