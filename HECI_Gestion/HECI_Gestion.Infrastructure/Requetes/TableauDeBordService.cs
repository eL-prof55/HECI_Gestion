using HECI_Gestion.Application.TableauDeBord;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Requetes;

public sealed class TableauDeBordService : ITableauDeBordService
{
    private const int NombreDernieresInscriptions = 10;

    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;
    private readonly IClock _clock;

    public TableauDeBordService(IDbContextFactory<HeciDbContext> dbContextFactory, IClock clock)
    {
        _dbContextFactory = dbContextFactory;
        _clock = clock;
    }

    public async Task<ResumeTableauDeBord> GetResumeAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var nombreEtudiants = await context.Etudiants.CountAsync(etudiant => !etudiant.IsDeleted, cancellationToken);

        var nombreInscriptionsActives = await context.Inscriptions
            .CountAsync(inscription => !inscription.IsDeleted && inscription.Statut == StatutInscription.Active, cancellationToken);

        var aujourdhui = _clock.UtcNow.ToLocalTime().Date;
        var debutDuMois = new DateTime(aujourdhui.Year, aujourdhui.Month, 1);

        var totalPaiementsDuMois = await context.Paiements
            .Where(paiement => !paiement.IsDeleted
                            && paiement.Statut == StatutPaiement.Valide
                            && paiement.DatePaiement >= debutDuMois)
            .SumAsync(paiement => (long?)paiement.Montant, cancellationToken) ?? 0;

        var anneeActive = await context.AnneesScolaires
            .AsNoTracking()
            .FirstOrDefaultAsync(annee => annee.Statut == StatutAnneeScolaire.Active && !annee.IsDeleted, cancellationToken);

        var dernieresInscriptions = await context.Inscriptions
            .AsNoTracking()
            .Include(inscription => inscription.Etudiant)
            .Include(inscription => inscription.Filiere)
            .Include(inscription => inscription.Niveau)
            .Where(inscription => !inscription.IsDeleted)
            .OrderByDescending(inscription => inscription.DateInscription)
            .ThenByDescending(inscription => inscription.CreatedAt)
            .Take(NombreDernieresInscriptions)
            .ToListAsync(cancellationToken);

        return new ResumeTableauDeBord(
            nombreEtudiants,
            nombreInscriptionsActives,
            totalPaiementsDuMois,
            anneeActive?.Libelle,
            dernieresInscriptions);
    }
}
