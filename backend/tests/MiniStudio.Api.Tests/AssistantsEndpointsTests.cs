using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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
                builder.UseSetting("ConnectionStrings:MiniStudio", $"Data Source={_dbPath}"));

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

    public void Dispose()
    {
        _factory.Dispose();
        // Le pool de connexions SQLite garde le fichier ouvert : on le vide avant de supprimer.
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
    }

    private record CreatedResponse(Guid Id);
    private record AssistantDto(Guid Id, string Name, string Model, DateTime CreatedAt);
}
