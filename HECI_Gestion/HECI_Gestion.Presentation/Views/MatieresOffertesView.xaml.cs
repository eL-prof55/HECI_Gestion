using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.MatieresOffertes;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class MatieresOffertesView : UserControl
{
    public MatieresOffertesView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerMatieresOffertesAsync();
    }

    private async Task ChargerMatieresOffertesAsync()
        => DgMatieresOffertes.ItemsSource = await ServicesApplication.Obtenir<IMatiereOfferteService>().GetAllAsync();

    private async void BtnAjouter_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelleMatiereOfferteWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Matière offerte enregistrée.");
            await ChargerMatieresOffertesAsync();
        }
    }
}
