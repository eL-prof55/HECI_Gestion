using System.Windows;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelleAnneeScolaireWindow : Window
{
    public NouvelleAnneeScolaireWindow()
    {
        InitializeComponent();

        // Valeurs proposées : la rentrée de septembre la plus proche
        var anneeDeRentree = DateTime.Today.Month >= 8 ? DateTime.Today.Year : DateTime.Today.Year - 1;
        TxtLibelle.Text = $"{anneeDeRentree}-{anneeDeRentree + 1}";
        DpDateDebut.SelectedDate = new DateTime(anneeDeRentree, 9, 1);
        DpDateFin.SelectedDate = new DateTime(anneeDeRentree + 1, 7, 31);
    }

    private async void BtnCreer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtLibelle.Text))
        {
            Messages.Avertissement("Le libellé est obligatoire.");
            return;
        }

        if (DpDateDebut.SelectedDate is not DateTime dateDebut || DpDateFin.SelectedDate is not DateTime dateFin)
        {
            Messages.Avertissement("Les dates de début et de fin sont obligatoires.");
            return;
        }

        if (dateFin <= dateDebut)
        {
            Messages.Avertissement("La date de fin doit être postérieure à la date de début.");
            return;
        }

        BtnCreer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IAnneeScolaireService>().CreerAsync(TxtLibelle.Text, dateDebut, dateFin);
            if (resultat.IsFailure)
            {
                Messages.Erreur(resultat.Error);
                return;
            }

            DialogResult = true;
        }
        finally
        {
            BtnCreer.IsEnabled = true;
        }
    }
}
