using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Utilisateurs;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class UtilisateursView : UserControl
{
    public UtilisateursView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerUtilisateursAsync();
    }

    private async Task ChargerUtilisateursAsync()
    {
        var resultat = await ServicesApplication.Obtenir<IUtilisateurService>().GetAllAsync();
        if (resultat.IsFailure)
        {
            Messages.Erreur(resultat.Error);
            return;
        }

        DgUtilisateurs.ItemsSource = resultat.Value;
    }

    private async void BtnNouvelUtilisateur_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelUtilisateurWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Utilisateur créé. Communiquez-lui son mot de passe provisoire.");
            await ChargerUtilisateursAsync();
        }
    }
}
