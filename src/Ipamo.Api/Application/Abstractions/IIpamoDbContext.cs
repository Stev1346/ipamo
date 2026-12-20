using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Ipamo.Application.Abstractions;

public interface IIpamoDbContext
{
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
