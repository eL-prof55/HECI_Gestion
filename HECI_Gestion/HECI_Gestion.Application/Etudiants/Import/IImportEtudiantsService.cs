using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Application.Etudiants.Import;

public interface IImportEtudiantsService
{
    /// <summary>Lit et contrôle le fichier sans rien enregistrer : chaque ligne est marquée prête ou en erreur.</summary>
    Task<Result<ApercuImportEtudiants>> AnalyserAsync(Stream fichierExcel, CancellationToken cancellationToken = default);

    /// <summary>Enregistre les lignes valides de l'aperçu, avec les mêmes règles qu'une création à la main.</summary>
    Task<BilanImportEtudiants> ImporterAsync(ApercuImportEtudiants apercu, CancellationToken cancellationToken = default);
}

public interface IModeleImportEtudiantsExcel
{
    /// <summary>Classeur vide avec les bons titres de colonnes, à remplir par la secrétaire.</summary>
    byte[] Generer();
}
