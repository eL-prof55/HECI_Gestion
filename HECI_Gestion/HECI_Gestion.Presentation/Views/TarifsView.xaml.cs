using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class TarifsView : UserControl
{
    public TarifsView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerTarifsAsync();
    }

    private async Task ChargerTarifsAsync()
        => DgTarifs.ItemsSource = await ServicesApplication.Obtenir<ITarifService>().GetAllAsync();

    private async void BtnNouveauTarif_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouveauTarifWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Tarif enregistré.");
            await ChargerTarifsAsync();
        }
    }
}
