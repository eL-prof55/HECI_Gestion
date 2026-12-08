using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Etudiants.Import;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.MatieresOffertes;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Application.Pantheons;
using HECI_Gestion.Application.Security;
using HECI_Gestion.Application.Semestres;
using HECI_Gestion.Application.TableauDeBord;
using HECI_Gestion.Application.Utilisateurs;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Infrastructure.Backup;
using HECI_Gestion.Infrastructure.Excel;
using HECI_Gestion.Infrastructure.Pdf;
using HECI_Gestion.Infrastructure.Persistence;
using HECI_Gestion.Infrastructure.Persistence.Repositories;
using HECI_Gestion.Infrastructure.Requetes;
using HECI_Gestion.Infrastructure.Security;
using HECI_Gestion.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Application de bureau : pas de portée par requête. Les dépôts et services sont sans état
    /// (un DbContext neuf par appel grâce à la fabrique), ils sont donc enregistrés en Transient.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        // Une seule instance de l'utilisateur connecté, exposée sous ses deux types.
        services.AddSingleton<CurrentUserService>();
        services.AddSingleton<ICurrentUser>(serviceProvider => serviceProvider.GetRequiredService<CurrentUserService>());

        services.AddDbContextFactory<HeciDbContext>(options =>
        {
            options.UseSqlite(connectionString);
            options.EnableSensitiveDataLogging(false);
        });

        services.AddSingleton(serviceProvider => new MigrationService(
            connectionString,
            serviceProvider.GetRequiredService<ILogger<MigrationService>>()));

        services.AddSingleton<IBackupService>(serviceProvider => new BackupService(
            connectionString,
            serviceProvider.GetRequiredService<IClock>(),
            serviceProvider.GetRequiredService<ILogger<BackupService>>()));

        services.AddTransient<DataSeeder>();
        services.AddTransient<IAuditService, AuditService>();

        // Dépôts
        services.AddTransient<IAnneeScolaireRepository, AnneeScolaireRepository>();
        services.AddTransient<ISemestreRepository, SemestreRepository>();
        services.AddTransient<IPantheonRepository, PantheonRepository>();
        services.AddTransient<IFiliereRepository, FiliereRepository>();
        services.AddTransient<INiveauRepository, NiveauRepository>();
        services.AddTransient<IEtudiantRepository, EtudiantRepository>();
        services.AddTransient<IInscriptionRepository, InscriptionRepository>();
        services.AddTransient<IPaiementRepository, PaiementRepository>();
        services.AddTransient<ITarifRepository, TarifRepository>();
        services.AddTransient<IMatiereRepository, MatiereRepository>();
        services.AddTransient<IMatiereOfferteRepository, MatiereOfferteRepository>();
        services.AddTransient<INoteRepository, NoteRepository>();
        services.AddTransient<IUtilisateurRepository, UtilisateurRepository>();

        // Services applicatifs
        services.AddTransient<IAnneeScolaireService, AnneeScolaireService>();
        services.AddTransient<ISemestreService, SemestreService>();
        services.AddTransient<IPantheonService, PantheonService>();
        services.AddTransient<IFiliereService, FiliereService>();
        services.AddTransient<INiveauService, NiveauService>();
        services.AddTransient<IEtudiantService, EtudiantService>();
        services.AddTransient<IInscriptionService, InscriptionService>();
        services.AddTransient<IPaiementService, PaiementService>();
        services.AddTransient<ITarifService, TarifService>();
        services.AddTransient<IExportImpayesExcel, ExportImpayesExcel>();
        services.AddTransient<ILecteurFichierExcel, LecteurClasseurExcel>();
        services.AddTransient<IModeleImportEtudiantsExcel, ModeleImportEtudiantsExcel>();
        services.AddTransient<IImportEtudiantsService, ImportEtudiantsService>();
        services.AddTransient<ISituationFinanciereService, SituationFinanciereService>();
        services.AddTransient<IMatiereService, MatiereService>();
        services.AddTransient<IMatiereOfferteService, MatiereOfferteService>();
        services.AddTransient<INoteService, NoteService>();
        services.AddTransient<IUtilisateurService, UtilisateurService>();
        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<IReleveService, ReleveService>();
        services.AddTransient<ITableauDeBordService, TableauDeBordService>();

        return services;
    }
}
