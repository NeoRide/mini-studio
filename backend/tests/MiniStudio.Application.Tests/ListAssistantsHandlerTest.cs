using MiniStudio.Domain;

namespace MiniStudio.Application.Tests;

public class ListAssistantsHandlerTest
{
    private readonly FakeAssistantRepository _repository = new();
    private readonly ListAssistantsHandler _handler;

    public ListAssistantsHandlerTest()
    {
        _handler = new ListAssistantsHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_WithTwoAssistants_ReturnsBoth()
    {
        var support = Assistant.Create("Support", "gpt-4o");
        var juriste = Assistant.Create("Juriste", "mistral-small");
        await _repository.AddAsync(support, CancellationToken.None);
        await _repository.AddAsync(juriste, CancellationToken.None);

        var assistants = await _handler.HandleAsync(CancellationToken.None);

        Assert.Equal(2, assistants.Count);
        Assert.Contains(support, assistants);
        Assert.Contains(juriste, assistants);
    }

    [Fact]
    public async Task HandleAsync_WithNoAssistant_ReturnsEmptyList()
    {
        var assistants = await _handler.HandleAsync(CancellationToken.None);

        Assert.Empty(assistants);
    }
}
