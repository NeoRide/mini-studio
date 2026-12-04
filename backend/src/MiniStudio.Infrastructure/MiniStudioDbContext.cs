using Microsoft.EntityFrameworkCore;
using MiniStudio.Domain;

namespace MiniStudio.Infrastructure;

public class MiniStudioDbContext(DbContextOptions<MiniStudioDbContext> options) : DbContext(options)
{
    public DbSet<Assistant> Assistants => Set<Assistant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assistant>(e =>
        {
            e.HasKey(a => a.Id);
        });
    }
}