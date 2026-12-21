using Microsoft.EntityFrameworkCore;
using MiniStudio.Application;
using MiniStudio.Domain;

namespace MiniStudio.Infrastructure;

public class EfAssistantRepository(MiniStudioDbContext db) : IAssistantRepository
{
    public async Task AddAsync(Assistant assistant, CancellationToken ct)
    {
        db.Assistants.Add(assistant);
        await db.SaveChangesAsync(ct);
    }

    public async Task<Assistant?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Assistants.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<Assistant>> ListAsync(CancellationToken ct)
    {
        return await db.Assistants.OrderByDescending(a => a.CreatedAt).ToListAsync(ct);
    }
}