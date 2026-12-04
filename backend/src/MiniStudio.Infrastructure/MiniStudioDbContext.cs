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
            // SQLite n'a pas de type date : relue, la date perd son Kind. On la remarque UTC.
            e.Property(a => a.CreatedAt)
                .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });
    }
}