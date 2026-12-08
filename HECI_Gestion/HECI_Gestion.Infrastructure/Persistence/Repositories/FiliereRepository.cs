using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class FiliereRepository : IFiliereRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public FiliereRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Filiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Filieres
            .AsNoTracking()
            .Include(filiere => filiere.Pantheon)
            .FirstOrDefaultAsync(filiere => filiere.Id == id && !filiere.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Filiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var requete = context.Filieres
            .AsNoTracking()
            .Include(filiere => filiere.Pantheon)
            .Where(filiere => !filiere.IsDeleted);

        if (actifsUniquement)
            requete = requete.Where(filiere => filiere.EstActive);

        return await requete.OrderBy(filiere => filiere.Libelle).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Filiere>> GetByPantheonAsync(Guid pantheonId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Filieres
            .AsNoTracking()
            .Where(filiere => filiere.PantheonId == pantheonId && !filiere.IsDeleted && filiere.EstActive)
            .OrderBy(filiere => filiere.Libelle)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid pantheonId, string code, Guid? filiereIdAExclure = null, CancellationToken cancellationToken = default)
    {
        var codeNormalise = (code ?? string.Empty).Trim().ToUpperInvariant();
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Filieres.AnyAsync(filiere =>
            filiere.PantheonId == pantheonId
            && filiere.Code == codeNormalise
            && !filiere.IsDeleted
            && (filiereIdAExclure == null || filiere.Id != filiereIdAExclure), cancellationToken);
    }

    public async Task AddAsync(Filiere filiere, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Filieres.Add(filiere);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Filiere filiere, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, filiere, cancellationToken);
    }
}
