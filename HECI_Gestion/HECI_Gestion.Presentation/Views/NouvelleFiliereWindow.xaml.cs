using System.Windows;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Application.Pantheons;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NouvelleFiliereWindow : Window
{
    public NouvelleFiliereWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerPantheonsAsync();
    }

    private async Task ChargerPantheonsAsync()
    {
        var pantheons = await ServicesApplication.Obtenir<IPantheonService>().GetAllAsync();
        CmbPantheon.ItemsSource = pantheons;
        if (pantheons.Count > 0)
            CmbPantheon.SelectedIndex = 0;
    }

    private async void BtnCreer_Click(object sender, RoutedEventArgs e)
    {
        if (CmbPantheon.SelectedValue is not Guid pantheonId)
        {
            Messages.Avertissement("Veuillez sélectionner un Panthéon.");
            return;
        }

        if (string.IsNullOrWhiteSpace(TxtCode.Text) || string.IsNullOrWhiteSpace(TxtLibelle.Text))
        {
            Messages.Avertissement("Le code et le libellé sont obligatoires.");
            return;
        }

        BtnCreer.IsEnabled = false;
        try
        {
            var resultat = await ServicesApplication.Obtenir<IFiliereService>().CreerAsync(pantheonId, TxtCode.Text, TxtLibelle.Text);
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
