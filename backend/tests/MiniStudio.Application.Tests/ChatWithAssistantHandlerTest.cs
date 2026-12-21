using MiniStudio.Domain;

namespace MiniStudio.Application.Tests;

public class ChatWithAssistantHandlerTest
{
    private readonly FakeAssistantRepository _repository = new();
    private readonly FakeAgentClient _agent = new();
    private readonly ChatWithAssistantHandler _handler;

    public ChatWithAssistantHandlerTest()
    {
        _handler = new ChatWithAssistantHandler(_repository, _agent);
    }

    [Fact]
    public async Task HandleAsync_WithExistingAssistant_SendsItsModelAndReturnsReply()
    {
        var assistant = Assistant.Create("Support", "qwen3.5");
        await _repository.AddAsync(assistant, CancellationToken.None);
        _agent.Reply = "Je peux vous aider.";

        var reply = await _handler.HandleAsync(assistant.Id, "Bonjour", CancellationToken.None);

        Assert.Equal("Je peux vous aider.", reply);
        Assert.Equal("qwen3.5", _agent.LastModel);   // le modèle vient de l'assistant, pas de l'appelant
        Assert.Equal("Bonjour", _agent.LastMessage);
    }

    [Fact]
    public async Task HandleAsync_WithUnknownAssistant_ReturnsNullWithoutCallingAgent()
    {
        var reply = await _handler.HandleAsync(Guid.NewGuid(), "Bonjour", CancellationToken.None);

        Assert.Null(reply);
        Assert.Equal(0, _agent.Calls);
    }
}
