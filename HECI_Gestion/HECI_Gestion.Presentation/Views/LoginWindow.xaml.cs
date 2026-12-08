using System.ComponentModel;
using System.Windows;
using HECI_Gestion.Application.Security;
using HECI_Gestion.Infrastructure.Security;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class LoginWindow : Window
{
    private bool _connexionReussie;

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TxtNomUtilisateur.Focus();
    }

    private async void BtnConnexion_Click(object sender, RoutedEventArgs e)
    {
        TxtErreur.Visibility = Visibility.Collapsed;

        var nomUtilisateur = TxtNomUtilisateur.Text.Trim();
        var motDePasse = TxtMotDePasse.Password;

        if (string.IsNullOrWhiteSpace(nomUtilisateur) || string.IsNullOrEmpty(motDePasse))
        {
            AfficherErreur("Veuillez renseigner tous les champs.");
            return;
        }

        BtnConnexion.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IAuthService>().AuthentifierAsync(nomUtilisateur, motDePasse);
            if (resultat.IsFailure)
            {
                AfficherErreur(resultat.Error.Message);
                TxtMotDePasse.Clear();
                TxtMotDePasse.Focus();
                return;
            }

            var utilisateur = resultat.Value;
            var utilisateurConnecte = ServicesApplication.Obtenir<CurrentUserService>();
            utilisateurConnecte.SetUser(utilisateur.Id, utilisateur.NomComplet, utilisateur.Role);

            if (utilisateur.DoitChangerMotDePasse)
            {
                var fenetreChangement = new ChangerMotDePasseWindow(motDePasse, estObligatoire: true) { Owner = this };
                if (fenetreChangement.ShowDialog() != true)
                {
                    utilisateurConnecte.Clear();
                    TxtMotDePasse.Clear();
                    AfficherErreur("Vous devez définir un nouveau mot de passe pour continuer.");
                    return;
                }
            }

            _connexionReussie = true;
            ((App)System.Windows.Application.Current).OuvrirFenetrePrincipale();
            Close();
        }
        finally
        {
            BtnConnexion.IsEnabled = true;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        // Fermer l'écran de connexion sans se connecter ferme l'application.
        if (!_connexionReussie)
            System.Windows.Application.Current.Shutdown();
    }

    private void AfficherErreur(string message)
    {
        TxtErreur.Text = message;
        TxtErreur.Visibility = Visibility.Visible;
    }
}
