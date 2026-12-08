using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class InscriptionsView : UserControl
{
    private const int NombreMaximumAffiche = 500;

    public InscriptionsView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerInscriptionsAsync();
    }

    private async Task ChargerInscriptionsAsync()
    {
        var inscriptions = await ServicesApplication.Obtenir<IInscriptionService>().GetRecentesAsync(NombreMaximumAffiche);
        DgInscriptions.ItemsSource = inscriptions;
        TxtNombreInscriptions.Text = inscriptions.Count >= NombreMaximumAffiche
            ? $"Les {NombreMaximumAffiche} inscriptions les plus récentes"
            : $"{inscriptions.Count} inscription(s)";
    }

    private async void BtnChangerStatut_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: Inscription inscription })
            return;

        var fenetre = new ChangerStatutInscriptionWindow(inscription) { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
            await ChargerInscriptionsAsync();
    }

    private async void BtnNouvelleInscription_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelleInscriptionWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Inscription enregistrée.");
            await ChargerInscriptionsAsync();
        }
    }
}
