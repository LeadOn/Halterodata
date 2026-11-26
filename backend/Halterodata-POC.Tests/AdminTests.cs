namespace Halterodata_POC.Tests;

using System.ComponentModel.DataAnnotations;
using Halterodata_POC.Presentation;
using Halterodata_POC.Presentation.Controllers;

public sealed class AdminTests
{
    [Theory]
    [InlineData("secret", "secret", true)]
    [InlineData("secret", "Secret", false)]
    [InlineData("secret", "secret2", false)]
    [InlineData("secret", "", false)]
    [InlineData("secret", null, false)]
    public void Admin_key_must_match_exactly(string configured, string? provided, bool expected)
    {
        Assert.Equal(expected, AdminApiKeyFilter.Matches(configured, provided));
    }

    [Fact]
    public void Only_one_import_runs_at_a_time()
    {
        var jobs = new ImportJobs();
        var first = new ImportJob([9], 0, DateTimeOffset.UnixEpoch);

        Assert.True(jobs.TryEnqueue(first));
        Assert.False(jobs.TryEnqueue(new ImportJob([10], 0, DateTimeOffset.UnixEpoch)));

        first.Start(DateTimeOffset.UnixEpoch);
        first.Succeed(DateTimeOffset.UnixEpoch);

        Assert.True(jobs.TryEnqueue(new ImportJob([10], 0, DateTimeOffset.UnixEpoch)));
        Assert.Equal("Succeeded", jobs.Find(first.Id)?.ToDto().Status);
    }

    [Theory]
    [InlineData(new[] { 9 }, 0, true)]
    [InlineData(new[] { 9, 10 }, 12045, true)]
    [InlineData(new int[0], 0, false)]
    [InlineData(new[] { 0 }, 0, false)]
    [InlineData(new[] { 9 }, -1, false)]
    public void Import_parameters_are_validated(int[] seasons, int after, bool valid)
    {
        var request = new ImportRequest { Seasons = [.. seasons], After = after };

        Assert.Equal(valid, Validator.TryValidateObject(request, new ValidationContext(request), null, validateAllProperties: true));
    }
}
