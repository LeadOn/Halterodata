// <copyright file="AdminApiKeyFilter.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation;

using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

/// <summary>
/// Restricts a route to callers sending the admin key (<c>ADMIN_API_KEY</c>) in the <c>X-Api-Key</c> header.
/// Without a configured key, the admin routes do not exist (404).
/// </summary>
public sealed class AdminApiKeyFilter : IAuthorizationFilter
{
    /// <summary>
    /// Name of the configuration key (or environment variable) holding the admin key.
    /// </summary>
    public const string ConfigurationKey = "ADMIN_API_KEY";

    /// <summary>
    /// Name of the request header carrying the key.
    /// </summary>
    public const string HeaderName = "X-Api-Key";

    private readonly IConfiguration configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminApiKeyFilter"/> class.
    /// </summary>
    /// <param name="configuration">Configuration holding the admin key.</param>
    public AdminApiKeyFilter(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    /// <summary>
    /// Compares the key sent with the configured one, in constant time.
    /// </summary>
    /// <param name="configuredKey">The configured key.</param>
    /// <param name="providedKey">The key sent by the caller.</param>
    /// <returns>Whether the caller may proceed.</returns>
    public static bool Matches(string configuredKey, string? providedKey)
    {
        return providedKey is not null
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(configuredKey), Encoding.UTF8.GetBytes(providedKey));
    }

    /// <inheritdoc />
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var configuredKey = this.configuration[ConfigurationKey];
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            context.Result = new NotFoundResult();
            return;
        }

        if (!Matches(configuredKey, context.HttpContext.Request.Headers[HeaderName].FirstOrDefault()))
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
