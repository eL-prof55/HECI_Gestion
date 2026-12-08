namespace HECI_Gestion.Application.Common;

public interface ILecteurFichierExcel
{
    /// <summary>
    /// Lit la première feuille d'un fichier .xlsx : une liste de lignes, chaque ligne étant une liste de textes.
    /// Lève InvalidDataException si le fichier n'est pas un classeur .xlsx lisible.
    /// </summary>
    IReadOnlyList<IReadOnlyList<string>> LirePremiereFeuille(Stream contenuDuFichier);
}
