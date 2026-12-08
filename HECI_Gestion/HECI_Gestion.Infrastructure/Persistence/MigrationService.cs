using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace HECI_Gestion.Infrastructure.Persistence;

public sealed record ScriptMigration(int Version, string NomFichier, string ContenuSql);

public sealed class MigrationService
{
    private static readonly Regex NumeroDeVersion = new(@"(\d{4})_[^.]+\.sql$", RegexOptions.Compiled);

    private readonly string _connectionString;
    private readonly ILogger<MigrationService> _logger;

    public MigrationService(string connectionString, ILogger<MigrationService> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        CreerDossierDeLaBase();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        // Les PRAGMA sont interdits dans une transaction : ils sont exécutés ici, une fois.
        await ExecuterAsync(connection, null, "PRAGMA foreign_keys = ON;", cancellationToken);
        await ExecuterAsync(connection, null, "PRAGMA journal_mode = WAL;", cancellationToken);
        await ExecuterAsync(connection, null, "PRAGMA synchronous = FULL;", cancellationToken);

        await ExecuterAsync(connection, null, """
            CREATE TABLE IF NOT EXISTS SchemaVersions (
                Version     INTEGER PRIMARY KEY,
                AppliedAt   TEXT    NOT NULL,
                ScriptName  TEXT    NOT NULL
            );
            """, cancellationToken);

        var versionActuelle = await LireVersionActuelleAsync(connection, cancellationToken);
        _logger.LogInformation("Version actuelle de la base : {Version}", versionActuelle);

        foreach (var script in ChargerScriptsIntegres())
        {
            if (script.Version <= versionActuelle)
                continue;

            _logger.LogInformation("Application de la migration {Script}...", script.NomFichier);

            await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(cancellationToken);
            try
            {
                await ExecuterAsync(connection, transaction, script.ContenuSql, cancellationToken);

                await ExecuterAsync(connection, transaction,
                    "INSERT INTO SchemaVersions (Version, AppliedAt, ScriptName) VALUES ($version, datetime('now'), $nom);",
                    cancellationToken,
                    ("$version", script.Version),
                    ("$nom", script.NomFichier));

                await transaction.CommitAsync(cancellationToken);
                _logger.LogInformation("Migration {Script} appliquée.", script.NomFichier);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }

    public static IReadOnlyList<ScriptMigration> ChargerScriptsIntegres()
    {
        var assembly = typeof(MigrationService).Assembly;
        var scripts = new List<ScriptMigration>();

        foreach (var nomRessource in assembly.GetManifestResourceNames())
        {
            var correspondance = NumeroDeVersion.Match(nomRessource);
            if (!correspondance.Success)
                continue;

            using var flux = assembly.GetManifestResourceStream(nomRessource)
                ?? throw new InvalidOperationException($"Ressource introuvable : {nomRessource}");
            using var lecteur = new StreamReader(flux, detectEncodingFromByteOrderMarks: true);

            var nomFichier = correspondance.Value;
            scripts.Add(new ScriptMigration(
                int.Parse(correspondance.Groups[1].Value),
                nomFichier,
                lecteur.ReadToEnd()));
        }

        var versionsEnDouble = scripts.GroupBy(script => script.Version).Where(groupe => groupe.Count() > 1).ToList();
        if (versionsEnDouble.Count > 0)
            throw new InvalidOperationException($"Deux scripts de migration portent le numéro {versionsEnDouble[0].Key}.");

        return scripts.OrderBy(script => script.Version).ToList();
    }

    private void CreerDossierDeLaBase()
    {
        var cheminBase = new SqliteConnectionStringBuilder(_connectionString).DataSource;
        var dossier = Path.GetDirectoryName(Path.GetFullPath(cheminBase));
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);
    }

    private static async Task<int> LireVersionActuelleAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        await using var commande = connection.CreateCommand();
        commande.CommandText = "SELECT COALESCE(MAX(Version), 0) FROM SchemaVersions;";
        var resultat = await commande.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(resultat);
    }

    private static async Task ExecuterAsync(
        SqliteConnection connection,
        SqliteTransaction? transaction,
        string sql,
        CancellationToken cancellationToken,
        params (string Nom, object Valeur)[] parametres)
    {
        await using var commande = connection.CreateCommand();
        commande.Transaction = transaction;
        commande.CommandText = sql;

        foreach (var (nom, valeur) in parametres)
            commande.Parameters.AddWithValue(nom, valeur);

        await commande.ExecuteNonQueryAsync(cancellationToken);
    }
}
