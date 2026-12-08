using System.Windows;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.MatieresOffertes;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelleMatiereOfferteWindow : Window
{
    private const int CoefficientMaximumEnCentiemes = 2000;

    public NouvelleMatiereOfferteWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerListesAsync();
    }

    private async Task ChargerListesAsync()
    {
        var annees = (await ServicesApplication.Obtenir<IAnneeScolaireService>().GetAllAsync())
            .Where(annee => annee.EstModifiable)
            .ToList();
        CmbAnnee.ItemsSource = annees;
        CmbAnnee.SelectedItem = annees.FirstOrDefault(annee => annee.Statut == StatutAnneeScolaire.Active) ?? annees.FirstOrDefault();

        CmbFiliere.ItemsSource = await ServicesApplication.Obtenir<IFiliereService>().GetAllAsync(actifsUniquement: true);
        CmbNiveau.ItemsSource = await ServicesApplication.Obtenir<INiveauService>().GetAllAsync(actifsUniquement: true);
        CmbMatiere.ItemsSource = await ServicesApplication.Obtenir<IMatiereService>().GetAllAsync(actifsUniquement: true);
    }

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (CmbAnnee.SelectedValue is not Guid anneeScolaireId ||
            CmbFiliere.SelectedValue is not Guid filiereId ||
            CmbNiveau.SelectedValue is not Guid niveauId ||
            CmbMatiere.SelectedValue is not Guid matiereId)
        {
            Messages.Avertissement("L'année, la filière, le niveau et la matière sont obligatoires.");
            return;
        }

        if (!SaisieNombre.EssayerLireDecimalEnCentiemes(TxtCoefficient.Text, out var coefficientEnCentiemes)
            || coefficientEnCentiemes <= 0
            || coefficientEnCentiemes > CoefficientMaximumEnCentiemes)
        {
            Messages.Avertissement("Le coefficient doit être un nombre entre 0,01 et 20 (ex : 1,5).");
            return;
        }

        if (!SaisieNombre.EssayerLireEntier(TxtVolumeHoraire.Text, out var volumeHoraire))
        {
            Messages.Avertissement("Le volume horaire doit être un nombre entier d'heures (0 si inconnu).");
            return;
        }

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IMatiereOfferteService>().CreerAsync(
                anneeScolaireId, filiereId, niveauId, matiereId, coefficientEnCentiemes, volumeHoraire);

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
