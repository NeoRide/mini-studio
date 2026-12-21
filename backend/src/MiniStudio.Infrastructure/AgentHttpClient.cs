using System.Net.Http.Json;
using MiniStudio.Application;

namespace MiniStudio.Infrastructure;

// Adapter : implémente le port IAgentClient en appelant le service Python (POST /chat).
// Le HttpClient est injecté déjà configuré (BaseAddress) par AddHttpClient dans Program.cs.
public class AgentHttpClient(HttpClient http) : IAgentClient
{
    public async Task<string> ChatAsync(string model, string message, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync("/chat", new { model, message }, ct);
        response.EnsureSuccessStatusCode();
        var chatResponse = await response.Content.ReadFromJsonAsync<ChatReply>(ct);
        return chatResponse?.Reply ?? throw new InvalidOperationException("ChatReply is empty");
    }

    private record ChatReply(string Reply);
}