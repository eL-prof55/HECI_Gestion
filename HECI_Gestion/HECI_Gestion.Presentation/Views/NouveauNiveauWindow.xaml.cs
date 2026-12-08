using System.Windows;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouveauNiveauWindow : Window
{
    public NouveauNiveauWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TxtOrdre.Focus();
    }

    private async void BtnCreer_Click(object sender, RoutedEventArgs e)
    {
        if (!SaisieNombre.EssayerLireEntier(TxtOrdre.Text, out var ordre) || ordre < 1)
        {
            Messages.Avertissement("L'ordre doit être un nombre entier supérieur à 0.");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtLibelle.Text))
        {
            Messages.Avertissement("Le libellé est obligatoire.");
            return;
        }

        BtnCreer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<INiveauService>().CreerAsync(ordre, TxtLibelle.Text);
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
