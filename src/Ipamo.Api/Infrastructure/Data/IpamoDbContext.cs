using Ipamo.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Ipamo.Infrastructure.Data;

public sealed class IpamoDbContext(DbContextOptions<IpamoDbContext> options)
    : DbContext(options), IIpamoDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(IpamoDbContext).Assembly);
    }
}
