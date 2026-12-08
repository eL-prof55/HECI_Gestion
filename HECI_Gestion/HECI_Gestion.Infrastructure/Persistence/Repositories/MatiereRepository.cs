using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class MatiereRepository : IMatiereRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public MatiereRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Matiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Matieres
            .AsNoTracking()
            .FirstOrDefaultAsync(matiere => matiere.Id == id && !matiere.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Matiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var requete = context.Matieres.AsNoTracking().Where(matiere => !matiere.IsDeleted);
        if (actifsUniquement)
            requete = requete.Where(matiere => matiere.EstActive);
        return await requete.OrderBy(matiere => matiere.Libelle).ToListAsync(cancellationToken);
    }

    // L'index SQL sur Code n'est pas filtré : un code supprimé logiquement reste pris.
    public async Task<bool> ExistsCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var codeNormalise = (code ?? string.Empty).Trim().ToUpperInvariant();
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Matieres.AnyAsync(matiere => matiere.Code == codeNormalise, cancellationToken);
    }

    public async Task AddAsync(Matiere matiere, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Matieres.Add(matiere);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Matiere matiere, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, matiere, cancellationToken);
    }
}
