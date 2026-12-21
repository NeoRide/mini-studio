using MiniStudio.Domain;

namespace MiniStudio.Application;

public class ListAssistantsHandler(IAssistantRepository assistantRepository)
{
    public async Task<IReadOnlyList<Assistant>> HandleAsync(CancellationToken ct) =>
        await assistantRepository.ListAsync(ct);
}