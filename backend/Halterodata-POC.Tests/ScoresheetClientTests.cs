namespace Halterodata_POC.Tests;

using System.Net;
using Halterodata_POC.External.Scoresheet;
using Microsoft.Extensions.Logging.Abstractions;

public sealed class ScoresheetClientTests
{
    [Fact]
    public async Task Transient_errors_are_retried()
    {
        var handler = new StubHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(ScoresheetPages.Season(ScoresheetPages.SeasonRow(1, "Coupe"))) });

        var competitions = await CreateClient(handler).GetCompetitionsAsync(9, default);

        Assert.Single(competitions);
        Assert.Equal(["/scoresheet/9", "/scoresheet/9"], handler.Paths);
    }

    [Fact]
    public async Task A_missing_page_fails_at_once()
    {
        var handler = new StubHandler(new HttpResponseMessage(HttpStatusCode.NotFound));

        await Assert.ThrowsAsync<HttpRequestException>(() => CreateClient(handler).GetResultsAsync(12, isTeam: true, default));
        Assert.Equal(["/scoresheet/team/competition/view/12"], handler.Paths);
    }

    private static ScoresheetClient CreateClient(StubHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = ScoresheetClient.BaseAddress }, NullLogger<ScoresheetClient>.Instance, TimeSpan.Zero);

    private sealed class StubHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> responses = new(responses);

        public List<string> Paths { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            this.Paths.Add(request.RequestUri!.AbsolutePath);
            return Task.FromResult(this.responses.Dequeue());
        }
    }
}
