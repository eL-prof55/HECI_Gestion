using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class PaiementRepository : IPaiementRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public PaiementRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Paiement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Paiements
            .AsNoTracking()
            .FirstOrDefaultAsync(paiement => paiement.Id == id && !paiement.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Paiement>> GetByInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Paiements
            .AsNoTracking()
            .Where(paiement => paiement.InscriptionId == inscriptionId && !paiement.IsDeleted)
            .OrderByDescending(paiement => paiement.DatePaiement)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Paiement>> GetRecentsAsync(int nombreMaximum, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Paiements
            .AsNoTracking()
            .Include(paiement => paiement.Inscription)
                .ThenInclude(inscription => inscription!.Etudiant)
            .Include(paiement => paiement.Inscription)
                .ThenInclude(inscription => inscription!.AnneeScolaire)
            .Where(paiement => !paiement.IsDeleted)
            .OrderByDescending(paiement => paiement.DatePaiement)
            .ThenByDescending(paiement => paiement.CreatedAt)
            .Take(nombreMaximum)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, int>> GetTotauxValidesParInscriptionAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var totaux = await context.Paiements
            .AsNoTracking()
            .Where(paiement => !paiement.IsDeleted
                            && paiement.Statut == StatutPaiement.Valide
                            && paiement.Inscription!.AnneeScolaireId == anneeScolaireId)
            .GroupBy(paiement => paiement.InscriptionId)
            .Select(groupe => new { InscriptionId = groupe.Key, Total = groupe.Sum(paiement => paiement.Montant) })
            .ToListAsync(cancellationToken);

        return totaux.ToDictionary(total => total.InscriptionId, total => total.Total);
    }

    public async Task AddAsync(Paiement paiement, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Paiements.Add(paiement);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Paiement paiement, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, paiement, cancellationToken);
    }
}
