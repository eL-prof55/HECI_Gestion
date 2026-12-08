using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class UtilisateurRepository : IUtilisateurRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public UtilisateurRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Utilisateur?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Utilisateurs
            .AsNoTracking()
            .FirstOrDefaultAsync(utilisateur => utilisateur.Id == id && !utilisateur.IsDeleted, cancellationToken);
    }

    public async Task<Utilisateur?> GetByNomUtilisateurAsync(string nomUtilisateur, CancellationToken cancellationToken = default)
    {
        var nomNormalise = Utilisateur.NormaliserNomUtilisateur(nomUtilisateur);
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Utilisateurs
            .AsNoTracking()
            .FirstOrDefaultAsync(utilisateur => utilisateur.NomUtilisateur == nomNormalise && !utilisateur.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Utilisateur>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Utilisateurs
            .AsNoTracking()
            .Where(utilisateur => !utilisateur.IsDeleted)
            .OrderBy(utilisateur => utilisateur.NomUtilisateur)
            .ToListAsync(cancellationToken);
    }

    // L'index SQL sur NomUtilisateur n'est pas filtré : un nom supprimé logiquement reste pris.
    public async Task<bool> ExistsNomUtilisateurAsync(string nomUtilisateur, CancellationToken cancellationToken = default)
    {
        var nomNormalise = Utilisateur.NormaliserNomUtilisateur(nomUtilisateur);
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Utilisateurs.AnyAsync(utilisateur => utilisateur.NomUtilisateur == nomNormalise, cancellationToken);
    }

    public async Task AddAsync(Utilisateur utilisateur, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Utilisateurs.Add(utilisateur);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Utilisateur utilisateur, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, utilisateur, cancellationToken);
    }
}
