using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Infrastructure.Persistence;
using HECI_Gestion.Infrastructure.Security;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Infrastructure.Tests;

/// <summary>
/// Vraie base SQLite dans un fichier temporaire, créée par les vrais scripts de migration
/// puis utilisée par les vrais dépôts EF : c'est ce test qui aurait détecté les erreurs de schéma.
/// </summary>
public sealed class BaseDeTestSqlite : IAsyncDisposable
{
    private readonly string _dossierTemporaire;
    private readonly ServiceProvider _fournisseurServices;

    private BaseDeTestSqlite(string dossierTemporaire, string connectionString, ServiceProvider fournisseurServices)
    {
        _dossierTemporaire = dossierTemporaire;
        ConnectionString = connectionString;
        _fournisseurServices = fournisseurServices;
    }

    public string ConnectionString { get; }

    public static async Task<BaseDeTestSqlite> CreerAsync()
    {
        var dossierTemporaire = Path.Combine(Path.GetTempPath(), "heci-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(dossierTemporaire, "Database"));
        var connectionString = $"Data Source={Path.Combine(dossierTemporaire, "Database", "ecole.db")};Pooling=False";

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(connectionString);
        var fournisseurServices = services.BuildServiceProvider();

        await fournisseurServices.GetRequiredService<MigrationService>().MigrateAsync();
        await fournisseurServices.GetRequiredService<DataSeeder>().SeedAsync();

        return new BaseDeTestSqlite(dossierTemporaire, connectionString, fournisseurServices);
    }

    public TService Obtenir<TService>() where TService : notnull
        => _fournisseurServices.GetRequiredService<TService>();

    public void ConnecterEnTantQue(RoleUtilisateur role)
        => Obtenir<CurrentUserService>().SetUser(Guid.NewGuid(), "Utilisateur de test", role);

    public async ValueTask DisposeAsync()
    {
        await _fournisseurServices.DisposeAsync();
        SqliteConnection.ClearAllPools();
        try
        {
            Directory.Delete(_dossierTemporaire, recursive: true);
        }
        catch (IOException)
        {
            // Fichier encore ouvert sous Windows : le dossier temporaire sera nettoyé par le système.
        }
    }

    public static ILogger<T> JournalVide<T>() => LoggerFactory.Create(_ => { }).CreateLogger<T>();
}
