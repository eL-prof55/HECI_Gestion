using System.Windows;
using HECI_Gestion.Application.Utilisateurs;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class ChangerMotDePasseWindow : Window
{
    private readonly string? _motDePasseActuelDejaSaisi;

    /// <param name="motDePasseActuelDejaSaisi">Fourni juste après la connexion : inutile de le redemander.</param>
    /// <param name="estObligatoire">Premier accès : le changement est exigé avant d'entrer dans l'application.</param>
    public ChangerMotDePasseWindow(string? motDePasseActuelDejaSaisi = null, bool estObligatoire = false)
    {
        InitializeComponent();
        _motDePasseActuelDejaSaisi = motDePasseActuelDejaSaisi;

        if (_motDePasseActuelDejaSaisi is not null)
            ZoneMotDePasseActuel.Visibility = Visibility.Collapsed;

        if (estObligatoire)
            TxtExplication.Text = "Pour sécuriser votre compte, choisissez un nouveau mot de passe " +
                                  "(au moins 8 caractères, avec au moins une lettre et un chiffre).";

        Loaded += (_, _) =>
        {
            if (_motDePasseActuelDejaSaisi is null) TxtMotDePasseActuel.Focus();
            else TxtNouveauMotDePasse.Focus();
        };
    }

    private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        TxtErreur.Visibility = Visibility.Collapsed;

        if (TxtNouveauMotDePasse.Password != TxtConfirmationMotDePasse.Password)
        {
            AfficherErreur("La confirmation ne correspond pas au nouveau mot de passe.");
            return;
        }

        var motDePasseActuel = _motDePasseActuelDejaSaisi ?? TxtMotDePasseActuel.Password;

        BtnEnregistrer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IUtilisateurService>()
                .ChangerMonMotDePasseAsync(motDePasseActuel, TxtNouveauMotDePasse.Password);

            if (resultat.IsFailure)
            {
                AfficherErreur(resultat.Error.Message);
                return;
            }

            Messages.Information("Votre mot de passe a été modifié.");
            DialogResult = true;
        }
        finally
        {
            BtnEnregistrer.IsEnabled = true;
        }
    }

    private void BtnAnnuler_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void AfficherErreur(string message)
    {
        TxtErreur.Text = message;
        TxtErreur.Visibility = Visibility.Visible;
    }
}
