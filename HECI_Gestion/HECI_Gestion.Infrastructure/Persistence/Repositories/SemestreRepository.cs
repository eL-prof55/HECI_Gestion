using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class SemestreRepository : ISemestreRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public SemestreRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Semestre?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Semestres
            .AsNoTracking()
            .FirstOrDefaultAsync(semestre => semestre.Id == id && !semestre.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Semestre>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Semestres
            .AsNoTracking()
            .Where(semestre => semestre.AnneeScolaireId == anneeScolaireId && !semestre.IsDeleted)
            .OrderBy(semestre => semestre.Numero)
            .ToListAsync(cancellationToken);
    }
}
