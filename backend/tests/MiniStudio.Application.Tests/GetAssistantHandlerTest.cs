using MiniStudio.Domain;

namespace MiniStudio.Application.Tests;

public class GetAssistantHandlerTest
{
    private readonly FakeAssistantRepository _repository = new();
    private readonly GetAssistantHandler _handler;

    public GetAssistantHandlerTest()
    {
        _handler = new GetAssistantHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_WithExistingId_ReturnsAssistant()
    {
        var newAssistant = Assistant.Create("Claude", "claude-sonnet-5-5");
        await _repository.AddAsync(newAssistant, CancellationToken.None);
        var assistant = await _handler.HandleAsync(newAssistant.Id, CancellationToken.None);

        Assert.Equal(newAssistant, assistant);
    }

    [Fact]
    public async Task HandleAsync_WithUnknownId_ReturnsNull()
    {
        var assistant = await _handler.HandleAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Null(assistant);
    }
}