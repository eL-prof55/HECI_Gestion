using System.Windows;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouveauPaiementWindow : Window
{
    private const int NombreMaximumInscriptionsProposees = 5000;

    public NouveauPaiementWindow()
    {
        InitializeComponent();
        DpDatePaiement.SelectedDate = DateTime.Today;
        Loaded += async (_, _) => await ChargerInscriptionsAsync();
    }

    private async Task ChargerInscriptionsAsync()
    {
        var inscriptions = await ServicesApplication.Obtenir<IInscriptionService>().GetRecentesAsync(NombreMaximumInscriptionsProposees);

        CmbInscription.ItemsSource = inscriptions
            .Where(inscription => !inscription.EstAnnulee && inscription.AnneeScolaire is { EstModifiable: true })
            .Select(inscription => new
            {
                inscription.Id,
                Libelle = $"{inscription.Etudiant?.Matricule} - {inscription.Etudiant?.NomComplet} ({inscription.AnneeScolaire?.Libelle})"
            })
            .ToList();
    }

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (CmbInscription.SelectedValue is not Guid inscriptionId)
        {
            Messages.Avertissement("Veuillez choisir une inscription dans la liste.");
            return;
        }

        if (!SaisieNombre.EssayerLireMontant(TxtMontant.Text, out var montant) || montant <= 0)
        {
            Messages.Avertissement("Le montant doit être un nombre entier positif (ex : 150 000).");
            return;
        }

        if (DpDatePaiement.SelectedDate is not DateTime datePaiement)
        {
            Messages.Avertissement("La date de paiement est obligatoire.");
            return;
        }

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IPaiementService>().EnregistrerAsync(
                inscriptionId, montant, datePaiement, TxtReference.Text, TxtCommentaire.Text);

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
