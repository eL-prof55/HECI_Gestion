using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Etudiants.Import;

public sealed class ImportEtudiantsService : IImportEtudiantsService
{
    public const int NombreMaximumDEtudiantsParFichier = 2000;
    private const int NombreDeLignesOuChercherLesTitres = 20;

    private readonly ILecteurFichierExcel _lecteurFichierExcel;
    private readonly IEtudiantRepository _etudiantRepository;
    private readonly IEtudiantService _etudiantService;
    private readonly IAuditService _auditService;

    public ImportEtudiantsService(
        ILecteurFichierExcel lecteurFichierExcel,
        IEtudiantRepository etudiantRepository,
        IEtudiantService etudiantService,
        IAuditService auditService)
    {
        _lecteurFichierExcel = lecteurFichierExcel;
        _etudiantRepository = etudiantRepository;
        _etudiantService = etudiantService;
        _auditService = auditService;
    }

    public async Task<Result<ApercuImportEtudiants>> AnalyserAsync(Stream fichierExcel, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<IReadOnlyList<string>> lignesDuFichier;
        try
        {
            lignesDuFichier = _lecteurFichierExcel.LirePremiereFeuille(fichierExcel);
        }
        catch (InvalidDataException exception)
        {
            return Result.Failure<ApercuImportEtudiants>(Error.Validation(exception.Message));
        }

        var indexLigneDesTitres = TrouverLigneDesTitres(lignesDuFichier);
        if (indexLigneDesTitres is null)
            return Result.Failure<ApercuImportEtudiants>(Error.Validation(
                "Aucune ligne de titres trouvée : la première ligne du tableau doit contenir au moins « Matricule », « Nom », « Prénoms » et « Sexe ». Utilisez le modèle."));

        var indexColonneParColonne = RepererColonnes(lignesDuFichier[indexLigneDesTitres.Value]);
        var colonnesObligatoiresManquantes = ColonnesImportEtudiants.ColonnesObligatoires
            .Where(colonne => !indexColonneParColonne.ContainsKey(colonne))
            .Select(ColonnesImportEtudiants.TitreDansLeModele)
            .ToList();
        if (colonnesObligatoiresManquantes.Count > 0)
            return Result.Failure<ApercuImportEtudiants>(Error.Validation(
                $"Colonne(s) obligatoire(s) absente(s) : {string.Join(", ", colonnesObligatoiresManquantes)}."));

        var lignesDEtudiants = new List<(int NumeroLigneExcel, IReadOnlyList<string> Cellules)>();
        for (var indexLigne = indexLigneDesTitres.Value + 1; indexLigne < lignesDuFichier.Count; indexLigne++)
        {
            if (lignesDuFichier[indexLigne].All(string.IsNullOrWhiteSpace))
                continue;
            lignesDEtudiants.Add((indexLigne + 1, lignesDuFichier[indexLigne]));
        }

        if (lignesDEtudiants.Count == 0)
            return Result.Failure<ApercuImportEtudiants>(Error.Validation("Le fichier ne contient aucun étudiant sous la ligne des titres."));
        if (lignesDEtudiants.Count > NombreMaximumDEtudiantsParFichier)
            return Result.Failure<ApercuImportEtudiants>(Error.Validation(
                $"Le fichier contient {lignesDEtudiants.Count} étudiants : le maximum est {NombreMaximumDEtudiantsParFichier} par import. Découpez le fichier."));

        var premiereLigneParMatricule = new Dictionary<string, int>();
        var lignesAnalysees = new List<LigneImportEtudiant>();

        foreach (var (numeroLigneExcel, cellules) in lignesDEtudiants)
        {
            var ligneAnalysee = await AnalyserLigneAsync(numeroLigneExcel, cellules, indexColonneParColonne, premiereLigneParMatricule, cancellationToken);
            lignesAnalysees.Add(ligneAnalysee);
        }

        return Result.Success(new ApercuImportEtudiants(lignesAnalysees));
    }

    public async Task<BilanImportEtudiants> ImporterAsync(ApercuImportEtudiants apercu, CancellationToken cancellationToken = default)
    {
        var nombreEtudiantsImportes = 0;
        var lignesRefusees = new List<LigneImportEtudiant>();

        foreach (var ligne in apercu.LignesValides)
        {
            var etudiant = ligne.Etudiant;
            var resultat = await _etudiantService.CreerAsync(
                etudiant.Matricule, etudiant.Nom, etudiant.Prenoms, etudiant.Sexe,
                etudiant.DateNaissance, etudiant.LieuNaissance, etudiant.Nationalite, etudiant.Telephone1,
                etudiant.Email, etudiant.Adresse, etudiant.Ville, etudiant.Telephone2,
                cancellationToken);

            if (resultat.IsSuccess)
                nombreEtudiantsImportes++;
            else
                lignesRefusees.Add(ligne with { Erreur = resultat.Error.Message });
        }

        if (nombreEtudiantsImportes > 0)
        {
            await _auditService.EnregistrerAsync(
                "Etudiant.Importer", "Etudiant",
                nouvellesValeurs: new { NombreEtudiantsImportes = nombreEtudiantsImportes, NombreLignesRefusees = lignesRefusees.Count },
                cancellationToken: cancellationToken);
        }

        return new BilanImportEtudiants(nombreEtudiantsImportes, lignesRefusees);
    }

    private async Task<LigneImportEtudiant> AnalyserLigneAsync(
        int numeroLigneExcel,
        IReadOnlyList<string> cellules,
        IReadOnlyDictionary<ColonneImportEtudiant, int> indexColonneParColonne,
        Dictionary<string, int> premiereLigneParMatricule,
        CancellationToken cancellationToken)
    {
        string? Cellule(ColonneImportEtudiant colonne)
            => indexColonneParColonne.TryGetValue(colonne, out var index) && index < cellules.Count ? cellules[index] : null;

        var dateDeNaissanceLue = LectureValeursExcel.LireDate(Cellule(ColonneImportEtudiant.DateNaissance));

        var etudiantAImporter = new EtudiantAImporter(
            Matricule: (Cellule(ColonneImportEtudiant.Matricule) ?? string.Empty).Trim().ToUpperInvariant(),
            Nom: (Cellule(ColonneImportEtudiant.Nom) ?? string.Empty).Trim(),
            Prenoms: (Cellule(ColonneImportEtudiant.Prenoms) ?? string.Empty).Trim(),
            Sexe: LectureValeursExcel.LireSexe(Cellule(ColonneImportEtudiant.Sexe)),
            DateNaissance: dateDeNaissanceLue.Date,
            LieuNaissance: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.LieuNaissance)),
            Nationalite: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Nationalite)),
            Telephone1: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Telephone1)),
            Telephone2: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Telephone2)),
            Email: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Email)),
            Adresse: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Adresse)),
            Ville: LectureValeursExcel.TexteOuNull(Cellule(ColonneImportEtudiant.Ville)));

        if (dateDeNaissanceLue.Erreur is not null)
            return new LigneImportEtudiant(numeroLigneExcel, etudiantAImporter, dateDeNaissanceLue.Erreur);

        var erreurDesReglesEtudiant = VerifierLesReglesDeLEtudiant(etudiantAImporter);
        if (erreurDesReglesEtudiant is not null)
            return new LigneImportEtudiant(numeroLigneExcel, etudiantAImporter, erreurDesReglesEtudiant);

        if (premiereLigneParMatricule.TryGetValue(etudiantAImporter.Matricule, out var premiereLigneAvecCeMatricule))
            return new LigneImportEtudiant(numeroLigneExcel, etudiantAImporter,
                $"Matricule en double dans le fichier (déjà à la ligne {premiereLigneAvecCeMatricule}).");
        premiereLigneParMatricule[etudiantAImporter.Matricule] = numeroLigneExcel;

        if (await _etudiantRepository.ExistsMatriculeAsync(etudiantAImporter.Matricule, cancellationToken))
            return new LigneImportEtudiant(numeroLigneExcel, etudiantAImporter, "Ce matricule existe déjà dans l'application.");

        return new LigneImportEtudiant(numeroLigneExcel, etudiantAImporter, null);
    }

    /// <summary>Applique les règles de l'entité Etudiant sans rien enregistrer.</summary>
    private static string? VerifierLesReglesDeLEtudiant(EtudiantAImporter etudiant)
    {
        try
        {
            Etudiant.Creer(etudiant.Matricule, etudiant.Nom, etudiant.Prenoms, etudiant.Sexe,
                etudiant.DateNaissance, etudiant.LieuNaissance, etudiant.Nationalite, etudiant.Telephone1,
                etudiant.Email, etudiant.Adresse, etudiant.Ville, etudiant.Telephone2);
            return null;
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return ErreursDomaine.VersErreur(exception).Message;
        }
    }

    private static int? TrouverLigneDesTitres(IReadOnlyList<IReadOnlyList<string>> lignesDuFichier)
    {
        var nombreDeLignesAExaminer = Math.Min(NombreDeLignesOuChercherLesTitres, lignesDuFichier.Count);
        for (var indexLigne = 0; indexLigne < nombreDeLignesAExaminer; indexLigne++)
        {
            if (lignesDuFichier[indexLigne].Any(cellule => ColonnesImportEtudiants.Reconnaitre(cellule) == ColonneImportEtudiant.Matricule))
                return indexLigne;
        }

        return null;
    }

    private static Dictionary<ColonneImportEtudiant, int> RepererColonnes(IReadOnlyList<string> ligneDesTitres)
    {
        var indexColonneParColonne = new Dictionary<ColonneImportEtudiant, int>();
        for (var indexColonne = 0; indexColonne < ligneDesTitres.Count; indexColonne++)
        {
            if (ColonnesImportEtudiants.Reconnaitre(ligneDesTitres[indexColonne]) is ColonneImportEtudiant colonne)
                indexColonneParColonne.TryAdd(colonne, indexColonne);
        }

        return indexColonneParColonne;
    }
}
