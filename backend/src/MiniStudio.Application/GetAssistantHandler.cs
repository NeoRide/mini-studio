using MiniStudio.Domain;

namespace MiniStudio.Application;

public class GetAssistantHandler(IAssistantRepository assistantRepository)
{
    public async Task<Assistant?> HandleAsync(Guid id, CancellationToken ct) => await assistantRepository.GetByIdAsync(id, ct);
}