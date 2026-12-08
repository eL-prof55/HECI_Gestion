using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class MatiereOfferteRepository : IMatiereOfferteRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public MatiereOfferteRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<IReadOnlyList<MatiereOfferte>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.MatieresOffertes
            .AsNoTracking()
            .Include(matiereOfferte => matiereOfferte.AnneeScolaire)
            .Include(matiereOfferte => matiereOfferte.Filiere)
            .Include(matiereOfferte => matiereOfferte.Niveau)
            .Include(matiereOfferte => matiereOfferte.Matiere)
            .Where(matiereOfferte => !matiereOfferte.IsDeleted)
            .OrderByDescending(matiereOfferte => matiereOfferte.AnneeScolaire!.DateDebut)
            .ThenBy(matiereOfferte => matiereOfferte.Filiere!.Libelle)
            .ThenBy(matiereOfferte => matiereOfferte.Niveau!.Ordre)
            .ThenBy(matiereOfferte => matiereOfferte.Matiere!.Libelle)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MatiereOfferte>> GetByClasseAsync(Guid anneeScolaireId, Guid filiereId, Guid niveauId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.MatieresOffertes
            .AsNoTracking()
            .Include(matiereOfferte => matiereOfferte.Matiere)
            .Where(matiereOfferte => matiereOfferte.AnneeScolaireId == anneeScolaireId
                                  && matiereOfferte.FiliereId == filiereId
                                  && matiereOfferte.NiveauId == niveauId
                                  && !matiereOfferte.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid anneeScolaireId, Guid filiereId, Guid niveauId, Guid matiereId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.MatieresOffertes.AnyAsync(matiereOfferte =>
            matiereOfferte.AnneeScolaireId == anneeScolaireId
            && matiereOfferte.FiliereId == filiereId
            && matiereOfferte.NiveauId == niveauId
            && matiereOfferte.MatiereId == matiereId
            && !matiereOfferte.IsDeleted, cancellationToken);
    }

    public async Task AddAsync(MatiereOfferte matiereOfferte, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.MatieresOffertes.Add(matiereOfferte);
        await context.SaveChangesAsync(cancellationToken);
    }
}
