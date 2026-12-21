using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniStudio.Application;
using MiniStudio.Infrastructure;

namespace MiniStudio.Api.Tests;

// xUnit crée une instance par test : constructeur = @BeforeEach, Dispose = @AfterEach.
// Chaque test a donc sa propre base SQLite temporaire.
public class AssistantsEndpointsTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"ministudio-test-{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> _factory;

    public AssistantsEndpointsTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:MiniStudio", $"Data Source={_dbPath}");
                // Pas de vrai service Python pendant les tests : on remplace l'agent par un faux.
                builder.ConfigureTestServices(services => services.AddSingleton<IAgentClient>(new EchoAgentClient()));
            });

        using var scope = _factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MiniStudioDbContext>().Database.Migrate();
    }

    [Fact]
    public async Task Post_puis_Get_renvoie_l_assistant_cree()
    {
        var client = _factory.CreateClient();

        var post = await client.PostAsJsonAsync("/assistants", new { name = "Support", model = "gpt-4o" });
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<CreatedResponse>();

        var get = await client.GetAsync($"/assistants/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var assistant = await get.Content.ReadFromJsonAsync<AssistantDto>();
        Assert.Equal("Support", assistant!.Name);
        Assert.Equal("gpt-4o", assistant.Model);
        // SQLite stocke la date en TEXT sans fuseau : elle doit ressortir en UTC (suffixe Z).
        Assert.Equal(DateTimeKind.Utc, assistant.CreatedAt.Kind);
    }

    [Fact]
    public async Task Get_inconnu_renvoie_404()
    {
        var client = _factory.CreateClient();

        var get = await client.GetAsync($"/assistants/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Get_liste_renvoie_les_assistants_du_plus_recent_au_plus_ancien()
    {
        var client = _factory.CreateClient();
        await client.PostAsJsonAsync("/assistants", new { name = "Premier", model = "gpt-4o" });
        // Écart volontaire : deux créations dans la même milliseconde auraient le même CreatedAt,
        // et l'ordre ne serait plus garanti.
        await Task.Delay(10);
        await client.PostAsJsonAsync("/assistants", new { name = "Second", model = "mistral-small" });

        var get = await client.GetAsync("/assistants");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var assistants = await get.Content.ReadFromJsonAsync<List<AssistantDto>>();
        Assert.Equal(new[] { "Second", "Premier" }, assistants!.Select(a => a.Name));
    }

    [Fact]
    public async Task Chat_avec_un_assistant_renvoie_la_reponse_de_l_agent()
    {
        var client = _factory.CreateClient();
        var post = await client.PostAsJsonAsync("/assistants", new { name = "Support", model = "qwen3.5" });
        var created = await post.Content.ReadFromJsonAsync<CreatedResponse>();

        var chat = await client.PostAsJsonAsync($"/assistants/{created!.Id}/chat", new { message = "Bonjour" });

        Assert.Equal(HttpStatusCode.OK, chat.StatusCode);
        var body = await chat.Content.ReadFromJsonAsync<ChatReplyDto>();
        Assert.Equal("[qwen3.5] Bonjour", body!.Reply);
    }

    [Fact]
    public async Task Chat_avec_un_assistant_inconnu_renvoie_404()
    {
        var client = _factory.CreateClient();

        var chat = await client.PostAsJsonAsync($"/assistants/{Guid.NewGuid()}/chat", new { message = "Bonjour" });

        Assert.Equal(HttpStatusCode.NotFound, chat.StatusCode);
    }

    public void Dispose()
    {
        _factory.Dispose();
        // Le pool de connexions SQLite garde le fichier ouvert : on le vide avant de supprimer.
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    private record CreatedResponse(Guid Id);
    private record ChatReplyDto(string Reply);

    // Faux agent qui renvoie « [modèle] message » : on vérifie ainsi que les deux arrivent bien.
    private class EchoAgentClient : IAgentClient
    {
        public Task<string> ChatAsync(string model, string message, CancellationToken ct)
            => Task.FromResult($"[{model}] {message}");
    }

    private record AssistantDto(Guid Id, string Name, string Model, DateTime CreatedAt);
}
