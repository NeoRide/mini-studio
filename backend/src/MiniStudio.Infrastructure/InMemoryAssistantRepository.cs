using System.Collections.Concurrent;
using MiniStudio.Application;
using MiniStudio.Domain;

namespace MiniStudio.Infrastructure;

public class InMemoryAssistantRepository : IAssistantRepository
{
    private readonly ConcurrentDictionary<Guid, Assistant> _assistants = new();

    public Task AddAsync(Assistant assistant, CancellationToken ct)
    {
        _assistants[assistant.Id] = assistant;
        return Task.CompletedTask;
    }

    public Task<Assistant?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return Task.FromResult(_assistants.GetValueOrDefault(id));
    }

    public Task<IReadOnlyList<Assistant>> ListAsync(CancellationToken ct)
    {
        return Task.FromResult<IReadOnlyList<Assistant>>(
            _assistants.Values.OrderByDescending(a => a.CreatedAt).ToList());
    }
}