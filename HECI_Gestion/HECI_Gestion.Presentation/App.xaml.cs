using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using HECI_Gestion.Infrastructure;
using HECI_Gestion.Infrastructure.Logging;
using HECI_Gestion.Infrastructure.Persistence;
using HECI_Gestion.Presentation.Commun;
using HECI_Gestion.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Presentation;

public partial class App : System.Windows.Application
{
    private const string NomMutexInstanceUnique = "Global\\HECI_Gestion_V3_SingleInstance";

    private Mutex? _mutexInstanceUnique;
    private bool _mutexAcquis;
    private IHost? _host;
    private ILogger<App>? _logger;

    public IServiceProvider Services => _host?.Services
        ?? throw new InvalidOperationException("L'application n'est pas encore initialisée.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.GetCultureInfo("fr-FR").IetfLanguageTag)));

        _mutexInstanceUnique = new Mutex(true, NomMutexInstanceUnique, out _mutexAcquis);
        if (!_mutexAcquis)
        {
            Messages.Information("HECI Gestion est déjà ouvert sur ce poste.");
            Shutdown();
            return;
        }

        var dossierDonnees = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HECI Gestion");
        var dossierJournaux = Path.Combine(dossierDonnees, "Logs");
        foreach (var sousDossier in new[] { "Database", "Backups", "Photos", "Logs", "Config" })
            Directory.CreateDirectory(Path.Combine(dossierDonnees, sousDossier));

        var connectionString = $"Data Source={Path.Combine(dossierDonnees, "Database", "ecole.db")}";

        try
        {
            _host = Host.CreateDefaultBuilder()
                .UseHeciSerilog(dossierJournaux)
                .ConfigureServices((_, services) => services.AddInfrastructure(connectionString))
                .Build();

            _logger = _host.Services.GetRequiredService<ILogger<App>>();
            BrancherGestionnairesErreursGlobaux();

            await _host.Services.GetRequiredService<MigrationService>().MigrateAsync();
            await _host.Services.GetRequiredService<DataSeeder>().SeedAsync();
        }
        catch (Exception exception)
        {
            _logger?.LogCritical(exception, "Échec du démarrage de l'application.");
            MessageBox.Show(
                "HECI Gestion n'a pas pu démarrer : la base de données n'a pas pu être préparée.\n\n" +
                $"Détail : {exception.Message}\n\nLe journal se trouve dans : {dossierJournaux}",
                "HECI Gestion", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        new LoginWindow().Show();
    }

    public void OuvrirFenetrePrincipale()
    {
        var fenetrePrincipale = new MainWindow();
        MainWindow = fenetrePrincipale;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        fenetrePrincipale.Show();
    }

    public void SeDeconnecter(Window fenetreActuelle)
    {
        ServicesApplication.Obtenir<Infrastructure.Security.CurrentUserService>().Clear();

        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        var fenetreConnexion = new LoginWindow();
        MainWindow = fenetreConnexion;
        fenetreConnexion.Show();
        fenetreActuelle.Close();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();

        if (_mutexAcquis)
            _mutexInstanceUnique?.ReleaseMutex();
        _mutexInstanceUnique?.Dispose();

        base.OnExit(e);
    }

    private void BrancherGestionnairesErreursGlobaux()
    {
        DispatcherUnhandledException += (_, evenement) =>
        {
            _logger?.LogError(evenement.Exception, "Erreur non gérée dans l'interface.");
            Messages.ErreurInattendue();
            evenement.Handled = true;
        };

        TaskScheduler.UnobservedTaskException += (_, evenement) =>
        {
            _logger?.LogError(evenement.Exception, "Erreur non observée dans une tâche.");
            evenement.SetObserved();
        };

        AppDomain.CurrentDomain.UnhandledException += (_, evenement) =>
        {
            if (evenement.ExceptionObject is Exception exception)
                _logger?.LogCritical(exception, "Erreur fatale.");
        };
    }
}
