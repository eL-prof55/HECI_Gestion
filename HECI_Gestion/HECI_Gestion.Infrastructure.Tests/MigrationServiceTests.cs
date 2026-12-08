using HECI_Gestion.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;

namespace HECI_Gestion.Infrastructure.Tests;

public class MigrationServiceTests
{
    [Fact]
    public void LesScriptsSontIntegresALaDll_EtNumerotesSansTrou()
    {
        var scripts = MigrationService.ChargerScriptsIntegres();

        Assert.NotEmpty(scripts);
        Assert.Equal(Enumerable.Range(1, scripts.Count), scripts.Select(script => script.Version));
    }

    [Fact]
    public void AucunScriptNeContientDePragma()
    {
        foreach (var script in MigrationService.ChargerScriptsIntegres())
            Assert.DoesNotContain("PRAGMA", script.ContenuSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Migrer_SurBaseNeuve_PuisRelancer_NeRejoueRien()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();

        // Deuxième démarrage de l'application : aucune migration ne doit être rejouée.
        await baseDeTest.Obtenir<MigrationService>().MigrateAsync();

        await using var connexion = new SqliteConnection(baseDeTest.ConnectionString);
        await connexion.OpenAsync();
        await using var commande = connexion.CreateCommand();
        commande.CommandText = "SELECT COUNT(*), MAX(Version) FROM SchemaVersions;";
        await using var lecteur = await commande.ExecuteReaderAsync();
        await lecteur.ReadAsync();

        var nombreScripts = MigrationService.ChargerScriptsIntegres().Count;
        Assert.Equal(nombreScripts, lecteur.GetInt32(0));
        Assert.Equal(nombreScripts, lecteur.GetInt32(1));
    }

    [Fact]
    public async Task JournalDAudit_NePeutPasEtreModifieNiSupprime()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        await using var connexion = new SqliteConnection(baseDeTest.ConnectionString);
        await connexion.OpenAsync();

        await using var insertion = connexion.CreateCommand();
        insertion.CommandText = "INSERT INTO HistoriqueActions (Id, Action, Entite, DateHeure) VALUES ('A', 'Test', 'Test', '2026-12-04');";
        await insertion.ExecuteNonQueryAsync();

        await using var modification = connexion.CreateCommand();
        modification.CommandText = "UPDATE HistoriqueActions SET Action = 'Falsifiee';";
        await Assert.ThrowsAsync<SqliteException>(() => modification.ExecuteNonQueryAsync());

        await using var suppression = connexion.CreateCommand();
        suppression.CommandText = "DELETE FROM HistoriqueActions;";
        await Assert.ThrowsAsync<SqliteException>(() => suppression.ExecuteNonQueryAsync());
    }
}
