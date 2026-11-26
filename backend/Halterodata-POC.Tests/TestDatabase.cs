namespace Halterodata_POC.Tests;

using Halterodata_POC.Domain;
using Halterodata_POC.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// An in-memory SQLite database with the Halterodata schema, alive as long as the instance.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection connection = new("DataSource=:memory:");

    public TestDatabase()
    {
        this.connection.Open();
        using var context = this.CreateContext();
        context.Database.EnsureCreated();
    }

    /// <summary>A context with change tracking, as the importer uses.</summary>
    public HalterodataContext CreateContext() =>
        new SqliteHalterodataContext(new DbContextOptionsBuilder<HalterodataContext>().UseSqlite(this.connection).Options);

    /// <summary>A context without change tracking, as the API uses.</summary>
    public HalterodataContext CreateReadContext() =>
        new SqliteHalterodataContext(new DbContextOptionsBuilder<HalterodataContext>()
            .UseSqlite(this.connection)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .Options);

    public void Seed(params object[] entities)
    {
        using var context = this.CreateContext();
        context.AddRange(entities);
        context.SaveChanges();
    }

    public void Dispose() => this.connection.Dispose();

    public static Athlete Athlete(int licence, string name = "Jean DUPONT") =>
        new() { LicenceId = licence, FullName = name, CountryCode = "FRA" };

    public static Competition Competition(int scoresheetId, DateTime date, string name = "Coupe", string league = "IDF") =>
        new() { ScoresheetId = scoresheetId, Name = name, League = league, Date = date, State = CompetitionState.Closed };

    /// <summary>SQLite cannot sort or aggregate decimals: they are stored as doubles in tests only.</summary>
    private sealed class SqliteHalterodataContext(DbContextOptions<HalterodataContext> options) : HalterodataContext(options)
    {
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>().HaveConversion<double>();
        }
    }
}
