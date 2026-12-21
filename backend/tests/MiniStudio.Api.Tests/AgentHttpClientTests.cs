using System.Net;
using System.Text.Json;
using MiniStudio.Infrastructure;

namespace MiniStudio.Api.Tests;

// On teste l'adapter HTTP sans lancer le service Python :
// un faux HttpMessageHandler intercepte la requête et renvoie une réponse préparée.
public class AgentHttpClientTests
{
    [Fact]
    public async Task ChatAsync_PostsModelAndMessageToChat_AndReturnsReply()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """{"reply":"Salut !"}""");
        var client = new AgentHttpClient(new HttpClient(handler) { BaseAddress = new Uri("http://agents.test") });

        var reply = await client.ChatAsync("qwen3.5", "Bonjour", CancellationToken.None);

        Assert.Equal("Salut !", reply);
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("http://agents.test/chat", handler.Request.RequestUri!.ToString());
        // Le service Python attend exactement ces noms de champs, en minuscules.
        using var body = JsonDocument.Parse(handler.Body!);
        Assert.Equal("qwen3.5", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("Bonjour", body.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public async Task ChatAsync_WhenServiceFails_Throws()
    {
        var handler = new StubHandler(HttpStatusCode.InternalServerError, "boom");
        var client = new AgentHttpClient(new HttpClient(handler) { BaseAddress = new Uri("http://agents.test") });

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.ChatAsync("qwen3.5", "Bonjour", CancellationToken.None));
    }

    private class StubHandler(HttpStatusCode status, string responseJson) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Request = request;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            return new HttpResponseMessage(status) { Content = new StringContent(responseJson) };
        }
    }
}
