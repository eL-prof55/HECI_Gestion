using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Application.Pantheons;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouveauTarifWindow : Window
{
    public NouveauTarifWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerListesAsync();
    }

    private async Task ChargerListesAsync()
    {
        var annees = await ServicesApplication.Obtenir<IAnneeScolaireService>().GetAllAsync();
        CmbAnnee.ItemsSource = annees;
        CmbAnnee.SelectedItem = annees.FirstOrDefault(annee => annee.Statut == StatutAnneeScolaire.Active) ?? annees.FirstOrDefault();

        CmbNiveau.ItemsSource = await ServicesApplication.Obtenir<INiveauService>().GetAllAsync(actifsUniquement: true);
        CmbFiliere.ItemsSource = await ServicesApplication.Obtenir<IFiliereService>().GetAllAsync(actifsUniquement: true);
        CmbPantheon.ItemsSource = await ServicesApplication.Obtenir<IPantheonService>().GetAllAsync();
    }

    // Un tarif vise soit une filière, soit un Panthéon : choisir une filière efface le Panthéon.
    private void CmbFiliere_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CmbFiliere.SelectedItem is not null)
            CmbPantheon.SelectedItem = null;
        CmbPantheon.IsEnabled = CmbFiliere.SelectedItem is null;
    }

    private void BtnEffacerFiliere_Click(object sender, RoutedEventArgs e) => CmbFiliere.SelectedItem = null;

    private void BtnEffacerPantheon_Click(object sender, RoutedEventArgs e) => CmbPantheon.SelectedItem = null;

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (CmbAnnee.SelectedValue is not Guid anneeScolaireId || CmbNiveau.SelectedValue is not Guid niveauId)
        {
            Messages.Avertissement("L'année scolaire et le niveau sont obligatoires.");
            return;
        }

        if (!SaisieNombre.EssayerLireMontant(TxtMontant.Text, out var montant))
        {
            Messages.Avertissement("Le montant doit être un nombre entier positif (ex : 350 000).");
            return;
        }

        var filiereId = CmbFiliere.SelectedValue as Guid?;
        var pantheonId = filiereId is null ? CmbPantheon.SelectedValue as Guid? : null;

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<ITarifService>().CreerAsync(
                anneeScolaireId, niveauId, montant, pantheonId, filiereId);

            if (resultat.IsFailure)
            {
                Messages.Erreur(resultat.Error);
                return;
            }

            DialogResult = true;
        }
        finally
        {
            BtnEnregistrer.IsEnabled = true;
        }
    }
}
