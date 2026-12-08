using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Domain.Entities;

public class Etudiant : BaseEntity
{
    public string Matricule { get; private set; } = string.Empty;
    public string Nom { get; private set; } = string.Empty;
    public string Prenoms { get; private set; } = string.Empty;
    public string Sexe { get; private set; } = string.Empty;               // "M" ou "F"
    public DateTime? DateNaissance { get; private set; }
    public string? LieuNaissance { get; private set; }
    public string? Nationalite { get; private set; }
    public string? PhotoChemin { get; private set; }

    public string? Telephone1 { get; private set; }
    public string? Telephone2 { get; private set; }
    public string? Email { get; private set; }
    public string? Adresse { get; private set; }
    public string? Ville { get; private set; }

    // Colonnes normalisées pour une recherche insensible à la casse et aux accents
    public string NomNormalise { get; private set; } = string.Empty;
    public string PrenomsNormalise { get; private set; } = string.Empty;

    public string NomComplet => $"{Nom} {Prenoms}";

    private Etudiant() { }

    public static Etudiant Creer(
        string matricule,
        string nom,
        string prenoms,
        string sexe,
        DateTime? dateNaissance = null,
        string? lieuNaissance = null,
        string? nationalite = null,
        string? telephone1 = null,
        string? email = null,
        string? adresse = null,
        string? ville = null,
        string? telephone2 = null)
    {
        if (string.IsNullOrWhiteSpace(matricule))
            throw new ArgumentException("Le matricule est obligatoire.");

        var sexeNormalise = ValiderIdentite(nom, prenoms, sexe);

        var etudiant = new Etudiant
        {
            Matricule = matricule.Trim().ToUpperInvariant()
        };

        etudiant.AppliquerInformationsPersonnelles(
            nom, prenoms, sexeNormalise, dateNaissance, lieuNaissance, nationalite,
            telephone1, telephone2, email, adresse, ville);

        return etudiant;
    }

    public void ModifierInformationsPersonnelles(
        string nom,
        string prenoms,
        string sexe,
        DateTime? dateNaissance,
        string? lieuNaissance,
        string? nationalite,
        string? telephone1,
        string? telephone2,
        string? email,
        string? adresse,
        string? ville)
    {
        var sexeNormalise = ValiderIdentite(nom, prenoms, sexe);

        AppliquerInformationsPersonnelles(
            nom, prenoms, sexeNormalise, dateNaissance, lieuNaissance, nationalite,
            telephone1, telephone2, email, adresse, ville);
    }

    public void DefinirPhoto(string? cheminRelatif)
    {
        PhotoChemin = cheminRelatif;
    }

    private static string ValiderIdentite(string nom, string prenoms, string sexe)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(prenoms))
            throw new ArgumentException("Le prénom est obligatoire.");

        var sexeNormalise = (sexe ?? string.Empty).Trim().ToUpperInvariant();
        if (sexeNormalise is not ("M" or "F"))
            throw new ArgumentException("Le sexe doit être M ou F.");

        return sexeNormalise;
    }

    private void AppliquerInformationsPersonnelles(
        string nom,
        string prenoms,
        string sexeNormalise,
        DateTime? dateNaissance,
        string? lieuNaissance,
        string? nationalite,
        string? telephone1,
        string? telephone2,
        string? email,
        string? adresse,
        string? ville)
    {
        Nom = nom.Trim().ToUpperInvariant();
        Prenoms = prenoms.Trim();
        Sexe = sexeNormalise;
        DateNaissance = dateNaissance?.Date;
        LieuNaissance = TexteOuNull(lieuNaissance);
        Nationalite = TexteOuNull(nationalite);
        Telephone1 = TexteOuNull(telephone1);
        Telephone2 = TexteOuNull(telephone2);
        Email = TexteOuNull(email);
        Adresse = TexteOuNull(adresse);
        Ville = TexteOuNull(ville);

        NomNormalise = TexteRecherche.Normaliser(nom);
        PrenomsNormalise = TexteRecherche.Normaliser(prenoms);
    }

    private static string? TexteOuNull(string? texte)
        => string.IsNullOrWhiteSpace(texte) ? null : texte.Trim();
}
