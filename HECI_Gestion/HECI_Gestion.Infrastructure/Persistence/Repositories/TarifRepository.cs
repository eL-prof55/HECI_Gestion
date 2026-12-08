using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class TarifRepository : ITarifRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public TarifRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<TarifScolarite?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.TarifsScolarite
            .AsNoTracking()
            .FirstOrDefaultAsync(tarif => tarif.Id == id && !tarif.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<TarifScolarite>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.TarifsScolarite)
            .Where(tarif => tarif.AnneeScolaireId == anneeScolaireId && !tarif.IsDeleted)
            .OrderBy(tarif => tarif.Niveau!.Ordre)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TarifScolarite>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await AvecEntitesLiees(context.TarifsScolarite)
            .Where(tarif => !tarif.IsDeleted)
            .OrderByDescending(tarif => tarif.AnneeScolaire!.DateDebut)
            .ThenBy(tarif => tarif.Niveau!.Ordre)
            .ToListAsync(cancellationToken);
    }

    public async Task<TarifScolarite?> GetTarifAsync(
        Guid anneeScolaireId, Guid niveauId, Guid? filiereId = null, Guid? pantheonId = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        // Le plus récent d'abord : le résultat ne dépend plus de l'ordre physique des lignes.
        var tarifsDuNiveau = context.TarifsScolarite
            .AsNoTracking()
            .Where(tarif => tarif.AnneeScolaireId == anneeScolaireId
                         && tarif.NiveauId == niveauId
                         && !tarif.IsDeleted)
            .OrderByDescending(tarif => tarif.CreatedAt);

        if (filiereId.HasValue)
        {
            var tarifFiliere = await tarifsDuNiveau.FirstOrDefaultAsync(tarif => tarif.FiliereId == filiereId, cancellationToken);
            if (tarifFiliere is not null) return tarifFiliere;
        }

        if (pantheonId.HasValue)
        {
            var tarifPantheon = await tarifsDuNiveau.FirstOrDefaultAsync(tarif => tarif.PantheonId == pantheonId && tarif.FiliereId == null, cancellationToken);
            if (tarifPantheon is not null) return tarifPantheon;
        }

        return await tarifsDuNiveau.FirstOrDefaultAsync(tarif => tarif.FiliereId == null && tarif.PantheonId == null, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId, Guid? pantheonId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.TarifsScolarite.AnyAsync(tarif =>
            tarif.AnneeScolaireId == anneeScolaireId
            && tarif.NiveauId == niveauId
            && tarif.FiliereId == filiereId
            && tarif.PantheonId == pantheonId
            && !tarif.IsDeleted, cancellationToken);
    }

    public async Task AddAsync(TarifScolarite tarif, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.TarifsScolarite.Add(tarif);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TarifScolarite tarif, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, tarif, cancellationToken);
    }

    private static IQueryable<TarifScolarite> AvecEntitesLiees(IQueryable<TarifScolarite> tarifs)
        => tarifs
            .AsNoTracking()
            .Include(tarif => tarif.AnneeScolaire)
            .Include(tarif => tarif.Niveau)
            .Include(tarif => tarif.Filiere)
            .Include(tarif => tarif.Pantheon);
}
