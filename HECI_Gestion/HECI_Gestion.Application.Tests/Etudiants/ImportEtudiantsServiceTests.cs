using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Etudiants.Import;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Tests.Etudiants;

public class ImportEtudiantsServiceTests
{
    private sealed class LecteurExcelDeTest : ILecteurFichierExcel
    {
        public List<string[]> Lignes { get; } = new();
        public string? MessageDErreur { get; set; }

        public IReadOnlyList<IReadOnlyList<string>> LirePremiereFeuille(Stream contenuDuFichier)
            => MessageDErreur is null ? Lignes : throw new InvalidDataException(MessageDErreur);
    }

    private static readonly string[] TitresDuModele =
        { "Matricule", "Nom", "Prénoms", "Sexe", "Date de naissance", "Lieu de naissance", "Nationalité", "Téléphone 1", "Téléphone 2", "Email", "Adresse", "Ville" };

    private readonly LecteurExcelDeTest _lecteur = new();
    private readonly DepotEtudiantsEnMemoire _depotEtudiants = new();
    private readonly AuditEnMemoire _audit = new();
    private readonly ImportEtudiantsService _service;

    public ImportEtudiantsServiceTests()
    {
        var etudiantService = new EtudiantService(_depotEtudiants, _audit, new HorlogeFixe(), UtilisateurConnecteDeTest.Secretaire());
        _service = new ImportEtudiantsService(_lecteur, _depotEtudiants, etudiantService, _audit);
    }

    private Task<HECI_Gestion.Domain.Common.Result<ApercuImportEtudiants>> AnalyserAsync()
        => _service.AnalyserAsync(new MemoryStream());

    [Fact]
    public async Task FichierDuModele_ToutesLesColonnesSontLues()
    {
        _lecteur.Lignes.Add(new[] { "HECI — Modèle d'import des étudiants" });
        _lecteur.Lignes.Add(Array.Empty<string>());
        _lecteur.Lignes.Add(TitresDuModele);
        _lecteur.Lignes.Add(new[] { "hec-2026-010", "Mbarga", "Élodie", "féminin", "15/03/2005", "Yaoundé", "Camerounaise", "699000001", "677000002", "elodie@exemple.cm", "Bastos", "Yaoundé" });

        var ligne = Assert.Single((await AnalyserAsync()).Value.Lignes);

        Assert.True(ligne.EstValide);
        Assert.Equal(4, ligne.NumeroLigneExcel);
        Assert.Equal("HEC-2026-010", ligne.Etudiant.Matricule);
        Assert.Equal("F", ligne.Etudiant.Sexe);
        Assert.Equal(new DateTime(2005, 3, 15), ligne.Etudiant.DateNaissance);
        Assert.Equal("677000002", ligne.Etudiant.Telephone2);
        Assert.Equal("Yaoundé", ligne.Etudiant.Ville);
    }

    [Fact]
    public async Task ColonnesDansUnAutreOrdre_EtTitresSansAccents_SontReconnues()
    {
        _lecteur.Lignes.Add(new[] { "SEXE", "prenoms", "NOM", "matricule", "Date naissance" });
        _lecteur.Lignes.Add(new[] { "M", "Paul", "Atangana", "HEC-001", "38353" });

        var ligne = Assert.Single((await AnalyserAsync()).Value.Lignes);

        Assert.True(ligne.EstValide);
        Assert.Equal("Atangana", ligne.Etudiant.Nom);
        Assert.Equal(new DateTime(2005, 1, 1), ligne.Etudiant.DateNaissance);
    }

    [Fact]
    public async Task ColonneObligatoireAbsente_LeFichierEstRefuseEnNommantLaColonne()
    {
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms" });
        _lecteur.Lignes.Add(new[] { "HEC-001", "Atangana", "Paul" });

        var resultat = await AnalyserAsync();

        Assert.True(resultat.IsFailure);
        Assert.Contains("Sexe", resultat.Error.Message);
    }

    [Fact]
    public async Task ChaqueLigneFausse_ADesRaisonsPrecises_EtLesLignesVidesSontIgnorees()
    {
        _depotEtudiants.Etudiants.Add(Etudiant.Creer("HEC-EXISTANT", "Ancien", "Étudiant", "M"));
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms", "Sexe", "Date de naissance" });
        _lecteur.Lignes.Add(new[] { "HEC-001", "Atangana", "Paul", "M", "" });
        _lecteur.Lignes.Add(new[] { "", "", "", "", "" });
        _lecteur.Lignes.Add(new[] { "HEC-002", "", "Marie", "F", "" });
        _lecteur.Lignes.Add(new[] { "HEC-003", "Ngono", "Marie", "X", "" });
        _lecteur.Lignes.Add(new[] { "hec-001", "Doublon", "Paul", "M", "" });
        _lecteur.Lignes.Add(new[] { "HEC-EXISTANT", "Ancien", "Étudiant", "M", "" });
        _lecteur.Lignes.Add(new[] { "HEC-004", "Essomba", "Luc", "M", "31/02/2004" });

        var apercu = (await AnalyserAsync()).Value;
        string? ErreurDeLaLigne(int numeroLigneExcel) => apercu.Lignes.Single(ligne => ligne.NumeroLigneExcel == numeroLigneExcel).Erreur;

        Assert.Equal(6, apercu.Lignes.Count);
        Assert.Equal(1, apercu.NombreLignesValides);
        Assert.Null(ErreurDeLaLigne(2));
        Assert.Equal("Le nom est obligatoire.", ErreurDeLaLigne(4));
        Assert.Equal("Le sexe doit être M ou F.", ErreurDeLaLigne(5));
        Assert.Contains("ligne 2", ErreurDeLaLigne(6));
        Assert.Equal("Ce matricule existe déjà dans l'application.", ErreurDeLaLigne(7));
        Assert.Contains("JJ/MM/AAAA", ErreurDeLaLigne(8));
    }

    [Fact]
    public async Task Analyser_NEnregistreRien()
    {
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms", "Sexe" });
        _lecteur.Lignes.Add(new[] { "HEC-001", "Atangana", "Paul", "M" });

        await AnalyserAsync();

        Assert.Empty(_depotEtudiants.Etudiants);
    }

    [Fact]
    public async Task Importer_CreeSeulementLesLignesValides_EtJournaliseLImport()
    {
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms", "Sexe" });
        _lecteur.Lignes.Add(new[] { "HEC-001", "Atangana", "Paul", "M" });
        _lecteur.Lignes.Add(new[] { "HEC-002", "Ngono", "Marie", "?" });
        _lecteur.Lignes.Add(new[] { "HEC-003", "Essomba", "Luc", "Masculin" });

        var bilan = await _service.ImporterAsync((await AnalyserAsync()).Value);

        Assert.Equal(2, bilan.NombreEtudiantsImportes);
        Assert.Empty(bilan.LignesRefusees);
        Assert.Equal(new[] { "HEC-001", "HEC-003" }, _depotEtudiants.Etudiants.Select(etudiant => etudiant.Matricule));
        Assert.Contains("Etudiant.Importer", _audit.ActionsEnregistrees);
        Assert.Equal(2, _audit.ActionsEnregistrees.Count(action => action == "Etudiant.Creer"));
    }

    [Fact]
    public async Task MatriculeCreeEntreLAnalyseEtLImport_EstRefuseSansBloquerLesAutres()
    {
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms", "Sexe" });
        _lecteur.Lignes.Add(new[] { "HEC-001", "Atangana", "Paul", "M" });
        _lecteur.Lignes.Add(new[] { "HEC-002", "Ngono", "Marie", "F" });
        var apercu = (await AnalyserAsync()).Value;
        _depotEtudiants.Etudiants.Add(Etudiant.Creer("HEC-001", "Créé", "Entre-temps", "M"));

        var bilan = await _service.ImporterAsync(apercu);

        Assert.Equal(1, bilan.NombreEtudiantsImportes);
        Assert.Equal("Ce matricule existe déjà.", Assert.Single(bilan.LignesRefusees).Erreur);
    }

    [Fact]
    public async Task FichierIllisible_RenvoieLeMessageDuLecteur()
    {
        _lecteur.MessageDErreur = "Ce fichier n'est pas un classeur Excel .xlsx lisible.";

        var resultat = await AnalyserAsync();

        Assert.True(resultat.IsFailure);
        Assert.Equal("Ce fichier n'est pas un classeur Excel .xlsx lisible.", resultat.Error.Message);
    }

    [Fact]
    public async Task TropDeLignes_LeFichierEstRefuse()
    {
        _lecteur.Lignes.Add(new[] { "Matricule", "Nom", "Prénoms", "Sexe" });
        for (var numero = 0; numero <= ImportEtudiantsService.NombreMaximumDEtudiantsParFichier; numero++)
            _lecteur.Lignes.Add(new[] { $"HEC-{numero}", "Nom", "Prénom", "M" });

        Assert.True((await AnalyserAsync()).IsFailure);
    }

    [Theory]
    [InlineData("M", "M")]
    [InlineData("homme", "M")]
    [InlineData("Féminin", "F")]
    [InlineData(" f ", "F")]
    [InlineData("Autre", "Autre")]
    public void LireSexe_ReconnaitLesEcrituresCourantes(string valeurSaisie, string sexeAttendu)
    {
        Assert.Equal(sexeAttendu, LectureValeursExcel.LireSexe(valeurSaisie));
    }
}
