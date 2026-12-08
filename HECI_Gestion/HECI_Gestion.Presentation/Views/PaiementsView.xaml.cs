using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class PaiementsView : UserControl
{
    private const int NombreMaximumAffiche = 500;

    public PaiementsView()
    {
        InitializeComponent();

        // L'annulation d'un paiement est réservée aux administrateurs.
        ColonneActions.Visibility = ServicesApplication.UtilisateurConnecte.EstAdministrateur
            ? Visibility.Visible
            : Visibility.Collapsed;

        Loaded += async (_, _) => await ChargerPaiementsAsync();
    }

    private async Task ChargerPaiementsAsync()
    {
        var paiements = await ServicesApplication.Obtenir<IPaiementService>().GetRecentsAsync(NombreMaximumAffiche);
        DgPaiements.ItemsSource = paiements;
        TxtNombrePaiements.Text = paiements.Count >= NombreMaximumAffiche
            ? $"Les {NombreMaximumAffiche} paiements les plus récents"
            : $"{paiements.Count} paiement(s)";
    }

    private async void BtnNouveauPaiement_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouveauPaiementWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Paiement enregistré.");
            await ChargerPaiementsAsync();
        }
    }

    private async void BtnAnnulerPaiement_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid paiementId })
            return;

        var fenetreMotif = new SaisieMotifWindow(
            "Annuler le paiement",
            "Le paiement restera visible avec le statut « Annule ». Indiquez le motif de l'annulation.")
        {
            Owner = Window.GetWindow(this)
        };
        if (fenetreMotif.ShowDialog() != true)
            return;

        var resultat = await ServicesApplication.Obtenir<IPaiementService>().AnnulerAsync(paiementId, fenetreMotif.Motif);
        if (resultat.IsFailure)
        {
            Messages.Erreur(resultat.Error);
            return;
        }

        await ChargerPaiementsAsync();
    }
}
