using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class InscriptionRepository : IInscriptionRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public InscriptionRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Inscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.Inscriptions)
            .FirstOrDefaultAsync(inscription => inscription.Id == id && !inscription.IsDeleted, cancellationToken);
    }

    public async Task<Inscription?> GetNonAnnuleeByEtudiantAndAnneeAsync(Guid etudiantId, Guid anneeScolaireId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Inscriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(inscription => inscription.EtudiantId == etudiantId
                                   && inscription.AnneeScolaireId == anneeScolaireId
                                   && inscription.Statut != StatutInscription.Annulee
                                   && !inscription.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Inscription>> GetByEtudiantAsync(Guid etudiantId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.Inscriptions)
            .Where(inscription => inscription.EtudiantId == etudiantId && !inscription.IsDeleted)
            .OrderByDescending(inscription => inscription.DateInscription)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Inscription>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.Inscriptions)
            .Where(inscription => inscription.AnneeScolaireId == anneeScolaireId && !inscription.IsDeleted)
            .OrderBy(inscription => inscription.Etudiant!.Nom)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Inscription>> GetRecentesAsync(int nombreMaximum, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.Inscriptions)
            .Where(inscription => !inscription.IsDeleted)
            .OrderByDescending(inscription => inscription.DateInscription)
            .ThenByDescending(inscription => inscription.CreatedAt)
            .Take(nombreMaximum)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Inscription inscription, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Inscriptions.Add(inscription);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Inscription inscription, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, inscription, cancellationToken);
    }

    private static IQueryable<Inscription> AvecEntitesLiees(IQueryable<Inscription> inscriptions)
        => inscriptions
            .AsNoTracking()
            .Include(inscription => inscription.Etudiant)
            .Include(inscription => inscription.AnneeScolaire)
            .Include(inscription => inscription.Filiere)
            .ThenInclude(filiere => filiere!.Pantheon)
            .Include(inscription => inscription.Niveau);
}
