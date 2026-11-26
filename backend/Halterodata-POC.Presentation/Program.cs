// <copyright file="Program.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

// SA1200 wants using directives inside a namespace, which top-level statements cannot declare.
#pragma warning disable SA1200
using System.Reflection;
using Halterodata_POC.Application;
using Halterodata_POC.External;
using Halterodata_POC.Persistence;
using Halterodata_POC.Presentation;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.OpenApi;
#pragma warning restore SA1200

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration[Halterodata_POC.Persistence.DependencyInjection.ConnectionStringVariable]);
builder.Services.AddApplication();
builder.Services.AddExternal();

// Scoresheet imports, requested through the admin route and run in the background.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ImportJobs>();
builder.Services.AddHostedService<ImportBackgroundService>();
builder.Services.Configure<SyncOptions>(builder.Configuration.GetSection(SyncOptions.Section));
builder.Services.AddHostedService<DailySyncService>();
builder.Services.AddScoped<AdminApiKeyFilter>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod
        | HttpLoggingFields.RequestPath
        | HttpLoggingFields.RequestQuery
        | HttpLoggingFields.ResponseStatusCode
        | HttpLoggingFields.Duration;
    options.CombineLogs = true;
});
builder.Services.AddOutputCache(options => options.AddPolicy(
    OutputCachePolicies.Data,
    policy => policy.Expire(TimeSpan.FromMinutes(5)).SetVaryByQuery("*").Tag(OutputCachePolicies.DataTag)));

// Browsers may only call the API from the front-end's origins (configuration "Cors:AllowedOrigins").
// Server-side rendering is not concerned: CORS only applies to browsers.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .WithMethods(HttpMethods.Get)
    .AllowAnyHeader()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = typeof(Program).Assembly.GetName().Version?.ToString(3),
        Title = "Halterodata API",
        Description = "Results of French olympic weightlifting competitions, imported from Scoresheet.",
    });

    // XML documentation of the controllers and of the DTOs they return.
    foreach (var documentation in Directory.EnumerateFiles(AppContext.BaseDirectory, "Halterodata-POC.*.xml"))
    {
        options.IncludeXmlComments(documentation);
    }
});

var app = builder.Build();

app.UseResponseCompression();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpLogging();

// Swagger stays public on purpose: the API is public and read-only, and its documentation is linked.
app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1"));

app.UseCors();
app.UseOutputCache();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
