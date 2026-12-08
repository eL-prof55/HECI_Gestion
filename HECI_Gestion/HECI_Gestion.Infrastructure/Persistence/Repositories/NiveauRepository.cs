using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class NiveauRepository : INiveauRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public NiveauRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Niveau?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Niveaux
            .AsNoTracking()
            .FirstOrDefaultAsync(niveau => niveau.Id == id && !niveau.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Niveau>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var requete = context.Niveaux.AsNoTracking().Where(niveau => !niveau.IsDeleted);

        if (actifsUniquement)
            requete = requete.Where(niveau => niveau.EstActif);

        return await requete.OrderBy(niveau => niveau.Ordre).ToListAsync(cancellationToken);
    }

    // L'index SQL sur Ordre n'est pas filtré : un niveau supprimé logiquement bloque aussi l'ordre.
    public async Task<bool> ExistsByOrdreAsync(int ordre, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Niveaux.AnyAsync(niveau => niveau.Ordre == ordre, cancellationToken);
    }

    public async Task AddAsync(Niveau niveau, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Niveaux.Add(niveau);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Niveau niveau, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, niveau, cancellationToken);
    }
}
