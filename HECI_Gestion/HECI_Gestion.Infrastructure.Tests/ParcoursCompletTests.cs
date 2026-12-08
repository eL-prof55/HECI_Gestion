using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.MatieresOffertes;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Application.Pantheons;
using HECI_Gestion.Application.Semestres;
using HECI_Gestion.Application.TableauDeBord;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Tests;

/// <summary>
/// Parcours réel de bout en bout sur SQLite : chaque type d'entité est ajouté, modifié et relu par EF.
/// </summary>
public class ParcoursCompletTests
{
    private sealed record Classe(AnneeScolaire Annee, Filiere Filiere, Niveau Niveau, Etudiant Etudiant, Inscription Inscription);

    private static async Task<Classe> PreparerUneClasseAsync(BaseDeTestSqlite baseDeTest)
    {
        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Admin);

        var annee = (await baseDeTest.Obtenir<IAnneeScolaireService>()
            .CreerAsync("2026-2027", new DateTime(2026, 9, 1), new DateTime(2027, 7, 31))).Value;
        await baseDeTest.Obtenir<IAnneeScolaireService>().ActiverAsync(annee.Id);

        var pantheon = (await baseDeTest.Obtenir<IPantheonService>().GetAllAsync()).First(p => p.Code == "COM");
        var filiere = (await baseDeTest.Obtenir<IFiliereService>().CreerAsync(pantheon.Id, "GEST", "Gestion")).Value;
        var niveau = (await baseDeTest.Obtenir<INiveauService>().CreerAsync(1, "Licence 1")).Value;
        var etudiant = (await baseDeTest.Obtenir<IEtudiantService>()
            .CreerAsync("HEC-2026-001", "Mbarga", "Élodie", "F", telephone2: "699000002")).Value;
        var inscription = (await baseDeTest.Obtenir<IInscriptionService>()
            .InscrireNouveauAsync(etudiant.Id, annee.Id, filiere.Id, niveau.Id, DateTime.Today)).Value;

        return new Classe(annee, filiere, niveau, etudiant, inscription);
    }

    [Fact]
    public async Task Demarrage_CreeLesPantheonsEtLAdministrateur()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();

        var pantheons = await baseDeTest.Obtenir<IPantheonService>().GetAllAsync();

        Assert.Equal(3, pantheons.Count);
    }

    [Fact]
    public async Task Etudiant_CreationModificationEtRechercheSansAccent()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var etudiantService = baseDeTest.Obtenir<IEtudiantService>();

        var resultatsRecherche = await etudiantService.SearchAsync("elodie");
        var modification = await etudiantService.ModifierAsync(classe.Etudiant.Id, "Mbarga", "Élodie Grâce", "F",
            null, "Yaoundé", "Camerounaise", "699000001", "699000002", null, null, "Yaoundé");
        var relu = await etudiantService.GetByIdAsync(classe.Etudiant.Id);

        Assert.Single(resultatsRecherche);
        Assert.True(modification.IsSuccess);
        Assert.Equal("Élodie Grâce", relu!.Prenoms);
        Assert.Equal("699000002", relu.Telephone2);
    }

    [Fact]
    public async Task Secretaire_ModifieEtudiant_EtChangeLeStatutDInscription()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Secretaire);

        var modification = await baseDeTest.Obtenir<IEtudiantService>().ModifierAsync(classe.Etudiant.Id, "Mbarga", "Élodie", "F",
            null, "Douala", "Camerounaise", "677000000", null, null, null, "Douala");
        var changement = await baseDeTest.Obtenir<IInscriptionService>()
            .ChangerStatutAsync(classe.Inscription.Id, StatutInscription.Suspendue, "Dossier incomplet");
        var inscriptionRelue = await baseDeTest.Obtenir<IInscriptionService>().GetByIdAsync(classe.Inscription.Id);

        Assert.True(modification.IsSuccess);
        Assert.True(changement.IsSuccess);
        Assert.Equal(StatutInscription.Suspendue, inscriptionRelue!.Statut);
    }

    [Fact]
    public async Task ListeDesImpayes_SurSQLite_CalculeResteEtConserveLeTarif()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        await baseDeTest.Obtenir<ITarifService>().CreerAsync(classe.Annee.Id, classe.Niveau.Id, 300000);

        var etudiantSolde = (await baseDeTest.Obtenir<IEtudiantService>().CreerAsync("HEC-2026-002", "Atangana", "Paul", "M")).Value;
        var inscriptionSoldee = (await baseDeTest.Obtenir<IInscriptionService>()
            .InscrireNouveauAsync(etudiantSolde.Id, classe.Annee.Id, classe.Filiere.Id, classe.Niveau.Id, DateTime.Today)).Value;
        await baseDeTest.Obtenir<IPaiementService>().EnregistrerAsync(inscriptionSoldee.Id, 300000, DateTime.Today);
        await baseDeTest.Obtenir<IPaiementService>().EnregistrerAsync(classe.Inscription.Id, 100000, DateTime.Today);

        var impayes = await baseDeTest.Obtenir<ISituationFinanciereService>()
            .RechercherAsync(new FiltreSituationFinanciere(classe.Annee.Id));

        var ligne = Assert.Single(impayes.Lignes);
        Assert.Equal(classe.Etudiant.Id, ligne.EtudiantId);
        Assert.Equal("Gestion", ligne.Filiere);
        Assert.Equal(200000, ligne.ResteAPayer);
        Assert.Equal(300000, (await baseDeTest.Obtenir<IInscriptionService>().GetByIdAsync(inscriptionSoldee.Id))!.MontantAttendu);
    }

    [Fact]
    public async Task RechercheEtudiantsParPage_SurSQLite_CompteEtDecoupe()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Secretaire);
        var etudiantService = baseDeTest.Obtenir<IEtudiantService>();
        for (var numero = 1; numero <= 7; numero++)
            await etudiantService.CreerAsync($"HEC-2026-{numero:000}", $"Nom{numero}", "Prénom", "F");

        var page = await etudiantService.RechercherParPageAsync(null, 2, 3);

        Assert.Equal(7, page.NombreTotal);
        Assert.Equal(3, page.NombreDePages);
        Assert.Equal(new[] { "NOM4", "NOM5", "NOM6" }, page.Elements.Select(etudiant => etudiant.Nom));
    }

    [Fact]
    public async Task ImportExcel_SurSQLite_DuModeleRempliALaListeDesEtudiants()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        baseDeTest.ConnecterEnTantQue(RoleUtilisateur.Secretaire);
        await baseDeTest.Obtenir<IEtudiantService>().CreerAsync("HEC-2026-001", "Existant", "Déjà", "M");

        var feuille = new HECI_Gestion.Infrastructure.Excel.FeuilleExcel("Étudiants", new double[] { 10, 10, 10, 10, 10 });
        feuille.AjouterLigne(new[] { "Matricule", "Nom", "Prénoms", "Sexe", "Date de naissance" }
            .Select(titre => HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeTexte(titre)).ToArray());
        foreach (var (matricule, nom, sexe) in new[] { ("HEC-2026-002", "Atangana", "M"), ("HEC-2026-001", "Doublon", "M"), ("HEC-2026-003", "Ngono", "F") })
        {
            feuille.AjouterLigne(
                HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeTexte(matricule),
                HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeTexte(nom),
                HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeTexte("Prénom"),
                HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeTexte(sexe),
                HECI_Gestion.Infrastructure.Excel.CelluleExcel.DeMontant(38353));
        }
        var fichierExcel = HECI_Gestion.Infrastructure.Excel.ClasseurExcel.Ecrire(feuille);

        var importService = baseDeTest.Obtenir<HECI_Gestion.Application.Etudiants.Import.IImportEtudiantsService>();
        var apercu = (await importService.AnalyserAsync(new MemoryStream(fichierExcel))).Value;
        var bilan = await importService.ImporterAsync(apercu);
        var etudiantImporte = await baseDeTest.Obtenir<IEtudiantService>().SearchAsync("ngono");

        Assert.Equal(1, apercu.NombreLignesEnErreur);
        Assert.Equal(2, bilan.NombreEtudiantsImportes);
        Assert.Equal(new DateTime(2005, 1, 1), Assert.Single(etudiantImporte).DateNaissance);
    }

    [Fact]
    public async Task ExportExcel_EstEnregistreDansLesServices()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        Assert.NotNull(baseDeTest.Obtenir<IExportImpayesExcel>());
    }

    [Fact]
    public async Task Filiere_Desactivation_NeModifiePasLePantheon()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var filiereService = baseDeTest.Obtenir<IFiliereService>();
        var pantheonAvant = (await baseDeTest.Obtenir<IPantheonService>().GetAllAsync()).First(p => p.Id == classe.Filiere.PantheonId);

        var resultat = await filiereService.DesactiverAsync(classe.Filiere.Id);
        var filiereRelue = await filiereService.GetByIdAsync(classe.Filiere.Id);
        var pantheonApres = (await baseDeTest.Obtenir<IPantheonService>().GetAllAsync()).First(p => p.Id == classe.Filiere.PantheonId);

        Assert.True(resultat.IsSuccess);
        Assert.False(filiereRelue!.EstActive);
        Assert.Equal(pantheonAvant.UpdatedAt, pantheonApres.UpdatedAt);
    }

    [Fact]
    public async Task Notes_PremiereSaisie_PuisModification_EtMoyenne()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var matiereService = baseDeTest.Obtenir<IMatiereService>();
        var maths = (await matiereService.CreerAsync("MATH", "Mathématiques")).Value;
        var compta = (await matiereService.CreerAsync("COMPTA", "Comptabilité")).Value;
        var matiereOfferteService = baseDeTest.Obtenir<IMatiereOfferteService>();
        var mathsOfferte = (await matiereOfferteService.CreerAsync(classe.Annee.Id, classe.Filiere.Id, classe.Niveau.Id, maths.Id, 200)).Value;
        var comptaOfferte = (await matiereOfferteService.CreerAsync(classe.Annee.Id, classe.Filiere.Id, classe.Niveau.Id, compta.Id, 100)).Value;
        var semestre1 = (await baseDeTest.Obtenir<ISemestreService>().GetByAnneeAsync(classe.Annee.Id)).First(s => s.Numero == 1);
        var noteService = baseDeTest.Obtenir<INoteService>();

        var feuilleVide = await noteService.GetFeuilleDeNotesAsync(classe.Inscription.Id, semestre1.Id);
        var premiereSaisie = await noteService.EnregistrerFeuilleDeNotesAsync(classe.Inscription.Id, semestre1.Id, new[]
        {
            new SaisieNote(mathsOfferte.Id, 1200, false, "Bien"),
            new SaisieNote(comptaOfferte.Id, 1500, false, null)
        });
        var modification = await noteService.EnregistrerFeuilleDeNotesAsync(classe.Inscription.Id, semestre1.Id, new[]
        {
            new SaisieNote(mathsOfferte.Id, 1500, false, "Très bien"),
            new SaisieNote(comptaOfferte.Id, 1500, false, null)
        });
        var feuilleFinale = await noteService.GetFeuilleDeNotesAsync(classe.Inscription.Id, semestre1.Id);

        Assert.Equal(2, feuilleVide.Value.Lignes.Count);
        Assert.Null(feuilleVide.Value.Moyenne);
        Assert.Equal(2, premiereSaisie.Value);
        Assert.Equal(1, modification.Value);
        Assert.Equal(15.00m, feuilleFinale.Value.Moyenne);
        Assert.Equal(15.00m, await noteService.CalculerMoyenneAsync(classe.Inscription.Id, semestre1.Id));
    }

    [Fact]
    public async Task Notes_AnneeCloturee_SontEnLectureSeule()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var maths = (await baseDeTest.Obtenir<IMatiereService>().CreerAsync("MATH", "Mathématiques")).Value;
        var mathsOfferte = (await baseDeTest.Obtenir<IMatiereOfferteService>()
            .CreerAsync(classe.Annee.Id, classe.Filiere.Id, classe.Niveau.Id, maths.Id, 100)).Value;
        var semestre1 = (await baseDeTest.Obtenir<ISemestreService>().GetByAnneeAsync(classe.Annee.Id)).First();
        await baseDeTest.Obtenir<IAnneeScolaireService>().CloturerAsync(classe.Annee.Id);

        var feuille = await baseDeTest.Obtenir<INoteService>().GetFeuilleDeNotesAsync(classe.Inscription.Id, semestre1.Id);
        var enregistrement = await baseDeTest.Obtenir<INoteService>().EnregistrerFeuilleDeNotesAsync(
            classe.Inscription.Id, semestre1.Id, new[] { new SaisieNote(mathsOfferte.Id, 1000, false, null) });

        Assert.True(feuille.Value.EstVerrouillee);
        Assert.True(enregistrement.IsFailure);
    }

    [Fact]
    public async Task Paiements_EnregistrementAnnulationEtTarifParPantheon()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var paiementService = baseDeTest.Obtenir<IPaiementService>();
        var tarifService = baseDeTest.Obtenir<ITarifService>();

        await tarifService.CreerAsync(classe.Annee.Id, classe.Niveau.Id, 300000);
        await tarifService.CreerAsync(classe.Annee.Id, classe.Niveau.Id, 450000, pantheonId: classe.Filiere.PantheonId);
        var doublon = await tarifService.CreerAsync(classe.Annee.Id, classe.Niveau.Id, 999, pantheonId: classe.Filiere.PantheonId);

        var paiement = (await paiementService.EnregistrerAsync(classe.Inscription.Id, 100000, DateTime.Today, "REC-001")).Value;
        await paiementService.EnregistrerAsync(classe.Inscription.Id, 50000, DateTime.Today, "REC-002");
        var annulation = await paiementService.AnnulerAsync(paiement.Id, "Chèque refusé");

        var montantDu = await tarifService.GetMontantAsync(classe.Annee.Id, classe.Niveau.Id, classe.Filiere.Id, classe.Filiere.PantheonId);
        var montantSansTarifDefini = await tarifService.GetMontantAsync(classe.Annee.Id, Guid.NewGuid());
        var paiementsRecents = await paiementService.GetRecentsAsync();

        Assert.True(doublon.IsFailure);
        Assert.True(annulation.IsSuccess);
        Assert.Equal(50000, await paiementService.GetTotalPayeAsync(classe.Inscription.Id));
        Assert.Equal(450000, montantDu);
        Assert.Null(montantSansTarifDefini);
        Assert.Contains(paiementsRecents, p => p.Statut == StatutPaiement.Annule && p.Inscription!.Etudiant!.Matricule == "HEC-2026-001");
    }

    [Fact]
    public async Task Inscription_ChangementDeStatut_NeTouchePasAuxEntitesLiees()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var inscriptionService = baseDeTest.Obtenir<IInscriptionService>();

        await baseDeTest.Obtenir<IEtudiantService>().ModifierAsync(classe.Etudiant.Id, "Mbarga", "Nouveau Prénom", "F",
            null, null, null, null, null, null, null, null);
        // Le changement de statut ne doit écrire que la ligne de l'inscription.
        var resultat = await inscriptionService.ChangerStatutAsync(classe.Inscription.Id, StatutInscription.Suspendue);
        var etudiantRelu = await baseDeTest.Obtenir<IEtudiantService>().GetByIdAsync(classe.Etudiant.Id);
        var inscriptionRelue = await inscriptionService.GetByIdAsync(classe.Inscription.Id);

        Assert.True(resultat.IsSuccess);
        Assert.Equal(StatutInscription.Suspendue, inscriptionRelue!.Statut);
        Assert.Equal("Nouveau Prénom", etudiantRelu!.Prenoms);
    }

    [Fact]
    public async Task ModificationsConcurrentes_LaSecondeEstRefusee()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var depot = baseDeTest.Obtenir<IEtudiantRepository>();

        // Deux postes (ou deux fenêtres) lisent le même étudiant
        var copieDuPremierPoste = (await depot.GetByIdAsync(classe.Etudiant.Id))!;
        var copieDuSecondPoste = (await depot.GetByIdAsync(classe.Etudiant.Id))!;

        copieDuPremierPoste.ModifierInformationsPersonnelles("Mbarga", "Premier", "F", null, null, null, null, null, null, null, null);
        await depot.UpdateAsync(copieDuPremierPoste);

        copieDuSecondPoste.ModifierInformationsPersonnelles("Mbarga", "Second", "F", null, null, null, null, null, null, null, null);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => depot.UpdateAsync(copieDuSecondPoste));

        Assert.Equal("Premier", (await depot.GetByIdAsync(classe.Etudiant.Id))!.Prenoms);
    }

    [Fact]
    public async Task AnneeScolaire_ActivationRemplaceLAnneeActive()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        var anneeService = baseDeTest.Obtenir<IAnneeScolaireService>();
        var anneeSuivante = (await anneeService.CreerAsync("2027-2028", new DateTime(2027, 9, 1), new DateTime(2028, 7, 31))).Value;

        var resultat = await anneeService.ActiverAsync(anneeSuivante.Id);
        var ancienne = await anneeService.GetByIdAsync(classe.Annee.Id);
        var active = await anneeService.GetAnneeActiveAsync();

        Assert.True(resultat.IsSuccess);
        Assert.Equal(StatutAnneeScolaire.Cloturee, ancienne!.Statut);
        Assert.Equal(anneeSuivante.Id, active!.Id);
    }

    [Fact]
    public async Task TableauDeBord_CompteLesDonnees()
    {
        await using var baseDeTest = await BaseDeTestSqlite.CreerAsync();
        var classe = await PreparerUneClasseAsync(baseDeTest);
        await baseDeTest.Obtenir<IPaiementService>().EnregistrerAsync(classe.Inscription.Id, 75000, DateTime.Today);

        var resume = await baseDeTest.Obtenir<ITableauDeBordService>().GetResumeAsync();

        Assert.Equal(1, resume.NombreEtudiants);
        Assert.Equal(1, resume.NombreInscriptionsActives);
        Assert.Equal(75000, resume.TotalPaiementsDuMois);
        Assert.Equal("2026-2027", resume.LibelleAnneeActive);
        Assert.Single(resume.DernieresInscriptions);
    }
}
