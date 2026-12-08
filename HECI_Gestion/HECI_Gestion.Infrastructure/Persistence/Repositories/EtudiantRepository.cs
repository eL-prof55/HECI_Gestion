using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class EtudiantRepository : IEtudiantRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public EtudiantRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Etudiant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Etudiants
            .AsNoTracking()
            .FirstOrDefaultAsync(etudiant => etudiant.Id == id && !etudiant.IsDeleted, cancellationToken);
    }

    public async Task<Etudiant?> GetByMatriculeAsync(string matricule, CancellationToken cancellationToken = default)
    {
        var matriculeNormalise = (matricule ?? string.Empty).Trim().ToUpperInvariant();
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Etudiants
            .AsNoTracking()
            .FirstOrDefaultAsync(etudiant => etudiant.Matricule == matriculeNormalise && !etudiant.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Etudiant>> SearchAsync(string? termeNormalise, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await EtudiantsCorrespondant(context, termeNormalise)
            .OrderBy(etudiant => etudiant.Nom)
            .ThenBy(etudiant => etudiant.Prenoms)
            .ThenBy(etudiant => etudiant.Matricule)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CompterAsync(string? termeNormalise, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await EtudiantsCorrespondant(context, termeNormalise).CountAsync(cancellationToken);
    }

    private static IQueryable<Etudiant> EtudiantsCorrespondant(HeciDbContext context, string? termeNormalise)
    {
        var requete = context.Etudiants.AsNoTracking().Where(etudiant => !etudiant.IsDeleted);

        if (!string.IsNullOrWhiteSpace(termeNormalise))
        {
            requete = requete.Where(etudiant =>
                etudiant.Matricule.Contains(termeNormalise) ||
                etudiant.NomNormalise.Contains(termeNormalise) ||
                etudiant.PrenomsNormalise.Contains(termeNormalise) ||
                (etudiant.Telephone1 != null && etudiant.Telephone1.Contains(termeNormalise)));
        }

        return requete;
    }

    // L'index SQL sur Matricule n'est pas filtré : un matricule supprimé logiquement reste pris.
    public async Task<bool> ExistsMatriculeAsync(string matricule, CancellationToken cancellationToken = default)
    {
        var matriculeNormalise = (matricule ?? string.Empty).Trim().ToUpperInvariant();
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Etudiants.AnyAsync(etudiant => etudiant.Matricule == matriculeNormalise, cancellationToken);
    }

    public async Task AddAsync(Etudiant etudiant, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Etudiants.Add(etudiant);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Etudiant etudiant, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, etudiant, cancellationToken);
    }
}
