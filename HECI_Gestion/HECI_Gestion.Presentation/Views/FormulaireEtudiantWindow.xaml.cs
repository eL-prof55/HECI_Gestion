using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

/// <summary>Création d'un étudiant, ou modification quand un étudiant existant est fourni.</summary>
public partial class FormulaireEtudiantWindow : Window
{
    private readonly Etudiant? _etudiantAModifier;

    public FormulaireEtudiantWindow(Etudiant? etudiantAModifier = null)
    {
        InitializeComponent();
        _etudiantAModifier = etudiantAModifier;

        if (_etudiantAModifier is null)
        {
            CmbSexe.SelectedIndex = 0;
            Loaded += (_, _) => TxtMatricule.Focus();
            return;
        }

        Title = "Modifier l'étudiant";
        TxtTitre.Text = "Modifier l'étudiant";
        TxtSousTitre.Text = "Le matricule ne peut pas être modifié. Les changements sont enregistrés dans l'historique.";
        RemplirAvecEtudiantExistant(_etudiantAModifier);
        Loaded += (_, _) => TxtNom.Focus();
    }

    private bool EstEnModification => _etudiantAModifier is not null;

    private string SexeSelectionne => (CmbSexe.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

    private void RemplirAvecEtudiantExistant(Etudiant etudiant)
    {
        TxtMatricule.Text = etudiant.Matricule;
        TxtMatricule.IsReadOnly = true;
        TxtMatricule.IsEnabled = false;

        TxtNom.Text = etudiant.Nom;
        TxtPrenoms.Text = etudiant.Prenoms;
        CmbSexe.SelectedIndex = etudiant.Sexe == "F" ? 1 : 0;
        DpDateNaissance.SelectedDate = etudiant.DateNaissance;
        TxtLieuNaissance.Text = etudiant.LieuNaissance ?? string.Empty;
        TxtNationalite.Text = etudiant.Nationalite ?? string.Empty;
        TxtEmail.Text = etudiant.Email ?? string.Empty;
        TxtTelephone1.Text = etudiant.Telephone1 ?? string.Empty;
        TxtTelephone2.Text = etudiant.Telephone2 ?? string.Empty;
        TxtAdresse.Text = etudiant.Adresse ?? string.Empty;
        TxtVille.Text = etudiant.Ville ?? string.Empty;
    }

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtMatricule.Text) ||
            string.IsNullOrWhiteSpace(TxtNom.Text) ||
            string.IsNullOrWhiteSpace(TxtPrenoms.Text) ||
            string.IsNullOrWhiteSpace(SexeSelectionne))
        {
            Messages.Avertissement("Le matricule, le nom, les prénoms et le sexe sont obligatoires.");
            return;
        }

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var etudiantService = ServicesApplication.Obtenir<IEtudiantService>();

            var resultat = EstEnModification
                ? await etudiantService.ModifierAsync(
                    _etudiantAModifier!.Id,
                    TxtNom.Text,
                    TxtPrenoms.Text,
                    SexeSelectionne,
                    DpDateNaissance.SelectedDate,
                    TxtLieuNaissance.Text,
                    TxtNationalite.Text,
                    TxtTelephone1.Text,
                    TxtTelephone2.Text,
                    TxtEmail.Text,
                    TxtAdresse.Text,
                    TxtVille.Text)
                : await etudiantService.CreerAsync(
                    TxtMatricule.Text,
                    TxtNom.Text,
                    TxtPrenoms.Text,
                    SexeSelectionne,
                    DpDateNaissance.SelectedDate,
                    TxtLieuNaissance.Text,
                    TxtNationalite.Text,
                    TxtTelephone1.Text,
                    TxtEmail.Text,
                    TxtAdresse.Text,
                    TxtVille.Text,
                    TxtTelephone2.Text);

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
