using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class AnneeScolaireRepository : IAnneeScolaireRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public AnneeScolaireRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<AnneeScolaire?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.AnneesScolaires
            .AsNoTracking()
            .FirstOrDefaultAsync(annee => annee.Id == id && !annee.IsDeleted, cancellationToken);
    }

    public async Task<AnneeScolaire?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.AnneesScolaires
            .AsNoTracking()
            .FirstOrDefaultAsync(annee => annee.Statut == StatutAnneeScolaire.Active && !annee.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<AnneeScolaire>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.AnneesScolaires
            .AsNoTracking()
            .Where(annee => !annee.IsDeleted)
            .OrderByDescending(annee => annee.DateDebut)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByLibelleAsync(string libelle, CancellationToken cancellationToken = default)
    {
        var libelleNettoye = (libelle ?? string.Empty).Trim();
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.AnneesScolaires
            .AnyAsync(annee => annee.Libelle == libelleNettoye, cancellationToken);
    }

    public async Task AjouterAvecSemestresAsync(AnneeScolaire annee, IReadOnlyList<Semestre> semestres, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.AnneesScolaires.Add(annee);
        context.Semestres.AddRange(semestres);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(AnneeScolaire annee, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, annee, cancellationToken);
    }

    public async Task RemplacerAnneeActiveAsync(AnneeScolaire? ancienneAnneeActive, AnneeScolaire nouvelleAnneeActive, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        // Deux enregistrements successifs : l'index unique "une seule année active"
        // est vérifié à chaque instruction, il faut donc clôturer avant d'activer.
        if (ancienneAnneeActive is not null)
            await MiseAJourEntite.MettreAJourAsync(context, ancienneAnneeActive, cancellationToken);

        await MiseAJourEntite.MettreAJourAsync(context, nouvelleAnneeActive, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}
