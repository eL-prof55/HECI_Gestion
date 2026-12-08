using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Application.Pantheons;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;
using Microsoft.Win32;

namespace HECI_Gestion.Presentation.Views;

/// <summary>Liste des impayés et situation financière filtrée (cahier des charges §11.4 à §11.6 et §15).</summary>
public partial class ImpayesView : UserControl
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    public sealed record ChoixFiltre(Guid? Id, string Libelle);
    public sealed record ChoixStatutFinancier(FiltreStatutFinancier Filtre, string Libelle);

    private static readonly IReadOnlyList<ChoixStatutFinancier> StatutsFinanciers = new[]
    {
        new ChoixStatutFinancier(FiltreStatutFinancier.Impayes, "Impayés (non payé + partiel)"),
        new ChoixStatutFinancier(FiltreStatutFinancier.NonPaye, "Non payé"),
        new ChoixStatutFinancier(FiltreStatutFinancier.Partiel, "Paiement partiel"),
        new ChoixStatutFinancier(FiltreStatutFinancier.Complet, "Paiement complet"),
        new ChoixStatutFinancier(FiltreStatutFinancier.Tous, "Tous")
    };

    private ResultatSituationFinanciere? _dernierResultat;
    private string _descriptionDesFiltresDuDernierResultat = string.Empty;

    public ImpayesView()
    {
        InitializeComponent();
        BarrePaginationImpayes.PageDemandee += (_, numeroPage) => AfficherPage(numeroPage);
        Loaded += async (_, _) => await ChargerFiltresPuisRechercherAsync();
    }

    private async Task ChargerFiltresPuisRechercherAsync()
    {
        var annees = await ServicesApplication.Obtenir<IAnneeScolaireService>().GetAllAsync();
        CmbAnnee.ItemsSource = annees;
        CmbAnnee.SelectedItem = annees.FirstOrDefault(annee => annee.Statut == StatutAnneeScolaire.Active) ?? annees.FirstOrDefault();

        CmbPantheon.ItemsSource = AvecChoixTous((await ServicesApplication.Obtenir<IPantheonService>().GetAllAsync())
            .Select(pantheon => new ChoixFiltre(pantheon.Id, pantheon.Libelle)));
        CmbFiliere.ItemsSource = AvecChoixTous((await ServicesApplication.Obtenir<IFiliereService>().GetAllAsync(actifsUniquement: false))
            .Select(filiere => new ChoixFiltre(filiere.Id, filiere.Libelle)));
        CmbNiveau.ItemsSource = AvecChoixTous((await ServicesApplication.Obtenir<INiveauService>().GetAllAsync(actifsUniquement: false))
            .Select(niveau => new ChoixFiltre(niveau.Id, niveau.Libelle)));
        CmbStatutFinancier.ItemsSource = StatutsFinanciers;

        ReinitialiserFiltresSecondaires();
        await RechercherAsync();
    }

    private static List<ChoixFiltre> AvecChoixTous(IEnumerable<ChoixFiltre> choix)
        => new[] { new ChoixFiltre(null, "Tous") }.Concat(choix).ToList();

    private void ReinitialiserFiltresSecondaires()
    {
        CmbPantheon.SelectedIndex = 0;
        CmbFiliere.SelectedIndex = 0;
        CmbNiveau.SelectedIndex = 0;
        CmbStatutFinancier.SelectedIndex = 0;
    }

    private async Task RechercherAsync()
    {
        if (CmbAnnee.SelectedValue is not Guid anneeScolaireId)
        {
            _dernierResultat = null;
            DgSituations.ItemsSource = null;
            BtnExporterExcel.IsEnabled = false;
            return;
        }

        var filtre = new FiltreSituationFinanciere(
            anneeScolaireId,
            CmbPantheon.SelectedValue as Guid?,
            CmbFiliere.SelectedValue as Guid?,
            CmbNiveau.SelectedValue as Guid?,
            CmbStatutFinancier.SelectedValue is FiltreStatutFinancier statut ? statut : FiltreStatutFinancier.Impayes);

        BtnRechercher.IsEnabled = false;
        try
        {
            _dernierResultat = await ServicesApplication.Obtenir<ISituationFinanciereService>().RechercherAsync(filtre);
            _descriptionDesFiltresDuDernierResultat = DecrireLesFiltres();

            TxtNombreEtudiants.Text = _dernierResultat.Lignes.Count.ToString("N0", CultureFrancaise);
            TxtTotalAttendu.Text = FormaterMontant(_dernierResultat.TotalAttendu);
            TxtTotalPaye.Text = FormaterMontant(_dernierResultat.TotalPaye);
            TxtTotalReste.Text = FormaterMontant(_dernierResultat.TotalResteAPayer);
            BtnExporterExcel.IsEnabled = _dernierResultat.Lignes.Count > 0;

            AfficherPage(1);
        }
        finally
        {
            BtnRechercher.IsEnabled = true;
        }
    }

    private void AfficherPage(int numeroPage)
    {
        if (_dernierResultat is null)
            return;

        var page = Pagination.Decouper(_dernierResultat.Lignes, numeroPage, Pagination.TailleDePageParDefaut);
        DgSituations.ItemsSource = page.Elements;
        BarrePaginationImpayes.Afficher(page);
    }

    private string DecrireLesFiltres()
    {
        static string Libelle(object? choix) => choix switch
        {
            AnneeScolaire annee => annee.Libelle,
            ChoixFiltre choixFiltre => choixFiltre.Libelle,
            ChoixStatutFinancier choixStatut => choixStatut.Libelle,
            _ => "Tous"
        };

        return $"Année : {Libelle(CmbAnnee.SelectedItem)} · Panthéon : {Libelle(CmbPantheon.SelectedItem)} · "
             + $"Filière : {Libelle(CmbFiliere.SelectedItem)} · Niveau : {Libelle(CmbNiveau.SelectedItem)} · "
             + $"Situation : {Libelle(CmbStatutFinancier.SelectedItem)}";
    }

    private async void BtnRechercher_Click(object sender, RoutedEventArgs e) => await RechercherAsync();

    private async void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
    {
        ReinitialiserFiltresSecondaires();
        await RechercherAsync();
    }

    private async void BtnExporterExcel_Click(object sender, RoutedEventArgs e)
    {
        if (_dernierResultat is null || _dernierResultat.Lignes.Count == 0)
            return;

        var libelleAnnee = (CmbAnnee.SelectedItem as AnneeScolaire)?.Libelle ?? "annee";
        var fenetreEnregistrement = new SaveFileDialog
        {
            Filter = "Classeur Excel (*.xlsx)|*.xlsx",
            FileName = $"Impayes_{libelleAnnee}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (fenetreEnregistrement.ShowDialog() != true)
            return;

        BtnExporterExcel.IsEnabled = false;
        try
        {
            var contenuExcel = ServicesApplication.Obtenir<IExportImpayesExcel>()
                .Generer(_dernierResultat, _descriptionDesFiltresDuDernierResultat, DateTime.Now);
            await File.WriteAllBytesAsync(fenetreEnregistrement.FileName, contenuExcel);
            Messages.Information($"{_dernierResultat.Lignes.Count} ligne(s) exportée(s) vers Excel.");
        }
        catch (IOException)
        {
            Messages.Avertissement("Impossible d'enregistrer le fichier. S'il est ouvert dans Excel, fermez-le puis réessayez.");
        }
        catch (UnauthorizedAccessException)
        {
            Messages.Avertissement("Vous n'avez pas le droit d'écrire dans ce dossier. Choisissez un autre emplacement.");
        }
        finally
        {
            BtnExporterExcel.IsEnabled = true;
        }
    }

    private void DgSituations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DgSituations.SelectedItem is LigneSituationFinanciere ligne && Window.GetWindow(this) is MainWindow fenetrePrincipale)
            fenetrePrincipale.OuvrirFicheEtudiant(ligne.EtudiantId);
    }

    private static string FormaterMontant(long montant) => $"{montant.ToString("N0", CultureFrancaise)} FCFA";
}
