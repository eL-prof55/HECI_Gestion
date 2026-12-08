using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Common;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class ParametresView : UserControl
{
    public ParametresView()
    {
        InitializeComponent();

        var utilisateurConnecte = ServicesApplication.UtilisateurConnecte;
        TxtCompte.Text = $"{utilisateurConnecte.UserName} · " +
                         (utilisateurConnecte.EstAdministrateur ? "Administrateur" : "Secrétaire");

        Loaded += async (_, _) => await AfficherDerniereSauvegardeAsync();
    }

    private async Task AfficherDerniereSauvegardeAsync()
    {
        var sauvegardes = await ServicesApplication.Obtenir<IBackupService>().GetBackupsAsync();
        TxtDerniereSauvegarde.Text = sauvegardes.Count == 0
            ? "Aucune sauvegarde pour l'instant."
            : $"Dernière sauvegarde : {sauvegardes[0].CreatedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("fr-FR"))} " +
              $"({sauvegardes.Count} au total) — {System.IO.Path.GetDirectoryName(sauvegardes[0].FilePath)}";
    }

    private void BtnChangerMotDePasse_Click(object sender, RoutedEventArgs e)
    {
        new ChangerMotDePasseWindow { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    private async void BtnSauvegarder_Click(object sender, RoutedEventArgs e)
    {
        BtnSauvegarder.IsEnabled = false;
        try
        {
            var cheminSauvegarde = await ServicesApplication.Obtenir<IBackupService>().CreateBackupAsync("manuelle");
            Messages.Information($"Sauvegarde créée :\n{cheminSauvegarde}");
            await AfficherDerniereSauvegardeAsync();
        }
        finally
        {
            BtnSauvegarder.IsEnabled = true;
        }
    }
}
