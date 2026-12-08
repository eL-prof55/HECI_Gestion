using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class PantheonRepository : IPantheonRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public PantheonRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<IReadOnlyList<Pantheon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Pantheons
            .AsNoTracking()
            .Where(pantheon => !pantheon.IsDeleted)
            .OrderBy(pantheon => pantheon.Libelle)
            .ToListAsync(cancellationToken);
    }
}
