using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Application.Etudiants.Import;

public enum ColonneImportEtudiant
{
    Matricule,
    Nom,
    Prenoms,
    Sexe,
    DateNaissance,
    LieuNaissance,
    Nationalite,
    Telephone1,
    Telephone2,
    Email,
    Adresse,
    Ville
}

/// <summary>Titres de colonnes reconnus dans le fichier Excel, sans tenir compte des accents, majuscules et espaces.</summary>
public static class ColonnesImportEtudiants
{
    public static readonly IReadOnlyList<(ColonneImportEtudiant Colonne, string TitreDansLeModele)> ColonnesDuModele = new[]
    {
        (ColonneImportEtudiant.Matricule, "Matricule"),
        (ColonneImportEtudiant.Nom, "Nom"),
        (ColonneImportEtudiant.Prenoms, "Prénoms"),
        (ColonneImportEtudiant.Sexe, "Sexe"),
        (ColonneImportEtudiant.DateNaissance, "Date de naissance"),
        (ColonneImportEtudiant.LieuNaissance, "Lieu de naissance"),
        (ColonneImportEtudiant.Nationalite, "Nationalité"),
        (ColonneImportEtudiant.Telephone1, "Téléphone 1"),
        (ColonneImportEtudiant.Telephone2, "Téléphone 2"),
        (ColonneImportEtudiant.Email, "Email"),
        (ColonneImportEtudiant.Adresse, "Adresse"),
        (ColonneImportEtudiant.Ville, "Ville")
    };

    public static readonly IReadOnlyList<ColonneImportEtudiant> ColonnesObligatoires = new[]
    {
        ColonneImportEtudiant.Matricule,
        ColonneImportEtudiant.Nom,
        ColonneImportEtudiant.Prenoms,
        ColonneImportEtudiant.Sexe
    };

    private static readonly IReadOnlyDictionary<string, ColonneImportEtudiant> ColonneParTitreSimplifie =
        new Dictionary<string, ColonneImportEtudiant>
        {
            ["MATRICULE"] = ColonneImportEtudiant.Matricule,
            ["NOM"] = ColonneImportEtudiant.Nom,
            ["PRENOMS"] = ColonneImportEtudiant.Prenoms,
            ["PRENOM"] = ColonneImportEtudiant.Prenoms,
            ["SEXE"] = ColonneImportEtudiant.Sexe,
            ["DATEDENAISSANCE"] = ColonneImportEtudiant.DateNaissance,
            ["DATENAISSANCE"] = ColonneImportEtudiant.DateNaissance,
            ["LIEUDENAISSANCE"] = ColonneImportEtudiant.LieuNaissance,
            ["LIEUNAISSANCE"] = ColonneImportEtudiant.LieuNaissance,
            ["NATIONALITE"] = ColonneImportEtudiant.Nationalite,
            ["TELEPHONE1"] = ColonneImportEtudiant.Telephone1,
            ["TELEPHONE"] = ColonneImportEtudiant.Telephone1,
            ["TEL1"] = ColonneImportEtudiant.Telephone1,
            ["TELEPHONE2"] = ColonneImportEtudiant.Telephone2,
            ["TEL2"] = ColonneImportEtudiant.Telephone2,
            ["EMAIL"] = ColonneImportEtudiant.Email,
            ["EMAIL1"] = ColonneImportEtudiant.Email,
            ["ADRESSE"] = ColonneImportEtudiant.Adresse,
            ["VILLE"] = ColonneImportEtudiant.Ville
        };

    public static ColonneImportEtudiant? Reconnaitre(string? titreDeColonne)
        => ColonneParTitreSimplifie.TryGetValue(Simplifier(titreDeColonne), out var colonne) ? colonne : null;

    public static string TitreDansLeModele(ColonneImportEtudiant colonne)
        => ColonnesDuModele.First(colonneDuModele => colonneDuModele.Colonne == colonne).TitreDansLeModele;

    /// <summary>"Date de naissance" devient "DATEDENAISSANCE" ; "Téléphone 1" devient "TELEPHONE1".</summary>
    private static string Simplifier(string? titreDeColonne)
        => new(TexteRecherche.Normaliser(titreDeColonne).Where(char.IsLetterOrDigit).ToArray());
}
