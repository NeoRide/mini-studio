namespace MiniStudio.Application.Tests;

// Faux agent : enregistre ce qu'on lui demande et renvoie une réponse fixe.
public class FakeAgentClient : IAgentClient
{
    public string Reply { get; set; } = "Bonjour !";
    public int Calls { get; private set; }
    public string? LastModel { get; private set; }
    public string? LastMessage { get; private set; }

    public Task<string> ChatAsync(string model, string message, CancellationToken ct)
    {
        Calls++;
        LastModel = model;
        LastMessage = message;
        return Task.FromResult(Reply);
    }
}
