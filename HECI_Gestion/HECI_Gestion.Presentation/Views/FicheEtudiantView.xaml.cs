using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Application.Semestres;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;
using Microsoft.Win32;

namespace HECI_Gestion.Presentation.Views;

public partial class FicheEtudiantView : UserControl
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    private readonly Guid _etudiantId;
    private readonly Action _retourALaListe;
    private Inscription? _inscriptionActive;
    private Etudiant? _etudiant;

    public FicheEtudiantView(Guid etudiantId, Action retourALaListe)
    {
        InitializeComponent();
        _etudiantId = etudiantId;
        _retourALaListe = retourALaListe;
        Loaded += async (_, _) => await ChargerFicheAsync();
    }

    private async Task ChargerFicheAsync()
    {
        _etudiant = await ServicesApplication.Obtenir<IEtudiantService>().GetByIdAsync(_etudiantId);
        if (_etudiant is null)
        {
            Messages.Avertissement("Étudiant introuvable.");
            _retourALaListe();
            return;
        }

        AfficherInformationsPersonnelles(_etudiant);

        // Les inscriptions sont chargées une seule fois puis réutilisées.
        var inscriptions = await ServicesApplication.Obtenir<IInscriptionService>().GetByEtudiantAsync(_etudiantId);
        DgInscriptions.ItemsSource = inscriptions;
        _inscriptionActive = inscriptions.FirstOrDefault(inscription => inscription.Statut == StatutInscription.Active);

        await ChargerSituationFinanciereAsync();
        await ChargerSemestresDuReleveAsync();
    }

    private void AfficherInformationsPersonnelles(Etudiant etudiant)
    {
        TxtNomComplet.Text = etudiant.NomComplet;
        TxtMatricule.Text = $"Matricule {etudiant.Matricule}";
        TxtInitiales.Text = $"{etudiant.Nom.FirstOrDefault()}{etudiant.Prenoms.FirstOrDefault()}".ToUpperInvariant();

        TxtSexe.Text = etudiant.Sexe == "F" ? "Féminin" : "Masculin";
        TxtDateNaissance.Text = etudiant.DateNaissance?.ToString("dd/MM/yyyy", CultureFrancaise) ?? "—";
        TxtLieuNaissance.Text = etudiant.LieuNaissance ?? "—";
        TxtNationalite.Text = etudiant.Nationalite ?? "—";
        var telephonesRenseignes = new[] { etudiant.Telephone1, etudiant.Telephone2 }
            .Where(telephone => !string.IsNullOrWhiteSpace(telephone))
            .ToList();
        TxtTelephones.Text = telephonesRenseignes.Count > 0 ? string.Join("  ·  ", telephonesRenseignes) : "—";
        TxtEmail.Text = etudiant.Email ?? "—";
        TxtAdresse.Text = etudiant.Adresse ?? "—";
        TxtVille.Text = etudiant.Ville ?? "—";
    }

    private async Task ChargerSituationFinanciereAsync()
    {
        TxtStatutFinancier.Text = string.Empty;

        if (_inscriptionActive is null)
        {
            TxtTotalDu.Text = "—";
            TxtTotalPaye.Text = "—";
            TxtSolde.Text = "Aucune inscription active";
            TxtSolde.FontSize = 14;
            DgPaiementsEtudiant.ItemsSource = null;
            return;
        }

        var situation = await ServicesApplication.Obtenir<ISituationFinanciereService>()
            .GetSituationInscriptionAsync(_inscriptionActive.Id);

        if (situation is not null)
        {
            TxtTotalPaye.Text = FormaterMontant(situation.MontantPaye);

            if (situation.MontantAttendu is null)
            {
                TxtTotalDu.Text = "Tarif non défini";
                TxtTotalDu.Foreground = (System.Windows.Media.Brush)FindResource("PinceauAvertissement");
                TxtSolde.Text = "—";
            }
            else
            {
                TxtTotalDu.Text = FormaterMontant(situation.MontantAttendu.Value);
                TxtSolde.Text = FormaterMontant(situation.ResteAPayer);
                TxtSolde.Foreground = (System.Windows.Media.Brush)FindResource(situation.ResteAPayer > 0 ? "PinceauDanger" : "PinceauSucces");
            }

            TxtStatutFinancier.Text = situation.TropPercu > 0
                ? $"{situation.LibelleStatut} · trop-perçu : {FormaterMontant(situation.TropPercu)}"
                : situation.LibelleStatut;
        }

        DgPaiementsEtudiant.ItemsSource = await ServicesApplication.Obtenir<IPaiementService>().GetByInscriptionAsync(_inscriptionActive.Id);
    }

    private async Task ChargerSemestresDuReleveAsync()
    {
        if (_inscriptionActive is null)
        {
            TxtInfoReleve.Text = "L'étudiant n'a pas d'inscription active.";
            BtnGenererReleve.IsEnabled = false;
            return;
        }

        TxtInfoReleve.Text = $"Inscription {_inscriptionActive.AnneeScolaire?.Libelle} · " +
                             $"{_inscriptionActive.Filiere?.Libelle} · {_inscriptionActive.Niveau?.Libelle}";

        var semestres = await ServicesApplication.Obtenir<ISemestreService>().GetByAnneeAsync(_inscriptionActive.AnneeScolaireId);
        CmbSemestreReleve.ItemsSource = semestres;
        if (semestres.Count > 0)
            CmbSemestreReleve.SelectedIndex = 0;
    }

    private async void BtnGenererReleve_Click(object sender, RoutedEventArgs e)
    {
        if (_inscriptionActive is null || CmbSemestreReleve.SelectedValue is not Guid semestreId)
        {
            Messages.Avertissement("Veuillez sélectionner un semestre.");
            return;
        }

        var fenetreEnregistrement = new SaveFileDialog
        {
            Filter = "Fichier PDF (*.pdf)|*.pdf",
            FileName = $"Releve_{_etudiant?.Matricule}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };
        if (fenetreEnregistrement.ShowDialog() != true)
            return;

        BtnGenererReleve.IsEnabled = false;
        try
        {
            var contenuPdf = await ServicesApplication.Obtenir<IReleveService>().GenererReleveAsync(_inscriptionActive.Id, semestreId);
            await File.WriteAllBytesAsync(fenetreEnregistrement.FileName, contenuPdf);
            Messages.Information("Le relevé a été généré.");
        }
        catch (InvalidOperationException exception)
        {
            Messages.Avertissement(exception.Message);
        }
        finally
        {
            BtnGenererReleve.IsEnabled = true;
        }
    }

    private async void BtnModifierEtudiant_Click(object sender, RoutedEventArgs e)
    {
        if (_etudiant is null)
            return;

        var fenetre = new FormulaireEtudiantWindow(_etudiant) { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Les informations de l'étudiant ont été modifiées.");
            await ChargerFicheAsync();
        }
    }

    private async void BtnChangerStatutInscription_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: Inscription inscription })
            return;

        var fenetre = new ChangerStatutInscriptionWindow(inscription) { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
            await ChargerFicheAsync();
    }

    private void BtnRetour_Click(object sender, RoutedEventArgs e) => _retourALaListe();

    private static string FormaterMontant(int montant) => $"{montant.ToString("N0", CultureFrancaise)} FCFA";
}
