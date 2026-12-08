using System.Windows;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelleMatiereWindow : Window
{
    public NouvelleMatiereWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TxtCode.Focus();
    }

    private async void BtnCreer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtCode.Text) || string.IsNullOrWhiteSpace(TxtLibelle.Text))
        {
            Messages.Avertissement("Le code et le libellé sont obligatoires.");
            return;
        }

        BtnCreer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IMatiereService>().CreerAsync(TxtCode.Text, TxtLibelle.Text);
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
