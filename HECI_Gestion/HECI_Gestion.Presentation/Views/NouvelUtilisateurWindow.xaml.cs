using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Utilisateurs;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelUtilisateurWindow : Window
{
    public NouvelUtilisateurWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TxtNomUtilisateur.Focus();
    }

    private RoleUtilisateur RoleSelectionne
        => (CmbRole.SelectedItem as ComboBoxItem)?.Tag as string == nameof(RoleUtilisateur.Admin)
            ? RoleUtilisateur.Admin
            : RoleUtilisateur.Secretaire;

    private async void BtnCreer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNomUtilisateur.Text) || string.IsNullOrWhiteSpace(TxtNomComplet.Text))
        {
            Messages.Avertissement("Le nom d'utilisateur et le nom complet sont obligatoires.");
            return;
        }

        BtnCreer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IUtilisateurService>().CreerAsync(
                TxtNomUtilisateur.Text, TxtNomComplet.Text, TxtMotDePasse.Password, RoleSelectionne);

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
