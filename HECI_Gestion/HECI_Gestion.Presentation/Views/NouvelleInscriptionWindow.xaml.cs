using System.Windows;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelleInscriptionWindow : Window
{
    private const int NombreMaximumEtudiantsProposes = 5000;

    public NouvelleInscriptionWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerListesAsync();
    }

    private async Task ChargerListesAsync()
    {
        var etudiants = await ServicesApplication.Obtenir<IEtudiantService>().SearchAsync(null, 0, NombreMaximumEtudiantsProposes);
        CmbEtudiant.ItemsSource = etudiants
            .Select(etudiant => new { etudiant.Id, Libelle = $"{etudiant.Matricule} - {etudiant.NomComplet}" })
            .ToList();

        var annees = await ServicesApplication.Obtenir<IAnneeScolaireService>().GetAllAsync();
        var anneesModifiables = annees.Where(annee => annee.EstModifiable).ToList();
        CmbAnnee.ItemsSource = anneesModifiables;
        CmbAnnee.SelectedItem = anneesModifiables.FirstOrDefault(annee => annee.Statut == StatutAnneeScolaire.Active)
                                ?? anneesModifiables.FirstOrDefault();

        CmbFiliere.ItemsSource = await ServicesApplication.Obtenir<IFiliereService>().GetAllAsync(actifsUniquement: true);
        CmbNiveau.ItemsSource = await ServicesApplication.Obtenir<INiveauService>().GetAllAsync(actifsUniquement: true);
    }

    private async void BtnInscrire_Click(object sender, RoutedEventArgs e)
    {
        if (CmbEtudiant.SelectedValue is not Guid etudiantId ||
            CmbAnnee.SelectedValue is not Guid anneeScolaireId ||
            CmbFiliere.SelectedValue is not Guid filiereId ||
            CmbNiveau.SelectedValue is not Guid niveauId)
        {
            Messages.Avertissement("Veuillez choisir un étudiant dans la liste, une année, une filière et un niveau.");
            return;
        }

        BtnInscrire.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IInscriptionService>()
                .InscrireNouveauAsync(etudiantId, anneeScolaireId, filiereId, niveauId, DateTime.Today);

            if (resultat.IsFailure)
            {
                Messages.Erreur(resultat.Error);
                return;
            }

            DialogResult = true;
        }
        finally
        {
            BtnInscrire.IsEnabled = true;
        }
    }
}
