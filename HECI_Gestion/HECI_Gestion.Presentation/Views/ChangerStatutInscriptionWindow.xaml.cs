using System.Windows;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class ChangerStatutInscriptionWindow : Window
{
    public sealed record ChoixStatut(StatutInscription Statut, string Libelle);

    private static readonly IReadOnlyList<ChoixStatut> StatutsProposes = new[]
    {
        new ChoixStatut(StatutInscription.Active, "Active"),
        new ChoixStatut(StatutInscription.Suspendue, "Suspendue"),
        new ChoixStatut(StatutInscription.Abandon, "Abandon"),
        new ChoixStatut(StatutInscription.Transferee, "Transférée"),
        new ChoixStatut(StatutInscription.Terminee, "Terminée"),
        new ChoixStatut(StatutInscription.Annulee, "Annulée")
    };

    private readonly Inscription _inscription;

    public ChangerStatutInscriptionWindow(Inscription inscription)
    {
        InitializeComponent();
        _inscription = inscription;

        TxtInscription.Text = $"{inscription.Etudiant?.Matricule} - {inscription.Etudiant?.NomComplet} · " +
                              $"{inscription.AnneeScolaire?.Libelle} · {inscription.Filiere?.Libelle} {inscription.Niveau?.Libelle}";
        CmbStatut.ItemsSource = StatutsProposes;
        CmbStatut.SelectedValue = inscription.Statut;
    }

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (CmbStatut.SelectedValue is not StatutInscription nouveauStatut)
        {
            Messages.Avertissement("Veuillez choisir un statut.");
            return;
        }

        if (nouveauStatut == _inscription.Statut)
        {
            DialogResult = false;
            return;
        }

        if (nouveauStatut == StatutInscription.Annulee &&
            !Messages.Confirmer("Annuler cette inscription ?\n\nElle ne sera plus comptée dans les effectifs ni dans les impayés."))
            return;

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IInscriptionService>()
                .ChangerStatutAsync(_inscription.Id, nouveauStatut, TxtMotif.Text);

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
