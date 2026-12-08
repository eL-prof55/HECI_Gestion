using HECI_Gestion.Application.Common;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Infrastructure.Persistence;

public sealed class DataSeeder
{
    public const string NomUtilisateurAdministrateurParDefaut = "admin";
    public const string MotDePasseAdministrateurParDefaut = "admin123";

    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IClock _clock;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(
        IDbContextFactory<HeciDbContext> dbContextFactory,
        IPasswordHasher passwordHasher,
        IClock clock,
        ILogger<DataSeeder> logger)
    {
        _dbContextFactory = dbContextFactory;
        _passwordHasher = passwordHasher;
        _clock = clock;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        await SeedPantheonsAsync(context, cancellationToken);
        await SeedAdministrateurAsync(context, cancellationToken);
        await CreerSemestresManquantsAsync(context, cancellationToken);
    }

    private async Task SeedPantheonsAsync(HeciDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Pantheons.AnyAsync(cancellationToken))
            return;

        _logger.LogInformation("Initialisation des 3 Panthéons...");

        var maintenant = _clock.UtcNow;
        var pantheons = new[]
        {
            Pantheon.Creer("MED", "Médicale"),
            Pantheon.Creer("IND", "Industrielle"),
            Pantheon.Creer("COM", "Commerciale")
        };

        foreach (var pantheon in pantheons)
        {
            pantheon.MarkAsCreated(null, maintenant);
            context.Pantheons.Add(pantheon);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAdministrateurAsync(HeciDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Utilisateurs.AnyAsync(cancellationToken))
            return;

        var administrateur = Utilisateur.Creer(
            NomUtilisateurAdministrateurParDefaut,
            _passwordHasher.Hacher(MotDePasseAdministrateurParDefaut),
            "Administrateur HECI",
            RoleUtilisateur.Admin,
            doitChangerMotDePasse: true);

        administrateur.MarkAsCreated(null, _clock.UtcNow);
        context.Utilisateurs.Add(administrateur);
        await context.SaveChangesAsync(cancellationToken);

        // Le mot de passe n'est plus écrit dans le journal.
        _logger.LogInformation("Compte administrateur initial créé ; changement de mot de passe exigé à la première connexion.");
    }

    /// <summary>Les années créées avant cette version n'avaient aucun semestre : on crée S1 et S2.</summary>
    private async Task CreerSemestresManquantsAsync(HeciDbContext context, CancellationToken cancellationToken)
    {
        var anneesSansSemestre = await context.AnneesScolaires
            .Where(annee => !annee.IsDeleted)
            .Where(annee => !context.Semestres.Any(semestre => semestre.AnneeScolaireId == annee.Id))
            .Select(annee => annee.Id)
            .ToListAsync(cancellationToken);

        if (anneesSansSemestre.Count == 0)
            return;

        var maintenant = _clock.UtcNow;
        foreach (var anneeScolaireId in anneesSansSemestre)
        {
            var semestre1 = Semestre.Creer(anneeScolaireId, 1, "Semestre 1");
            var semestre2 = Semestre.Creer(anneeScolaireId, 2, "Semestre 2");
            semestre1.MarkAsCreated(null, maintenant);
            semestre2.MarkAsCreated(null, maintenant);
            context.Semestres.AddRange(semestre1, semestre2);
        }

        await context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Semestres créés pour {Nombre} année(s) scolaire(s).", anneesSansSemestre.Count);
    }
}
