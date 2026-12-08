using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Niveaux;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class NiveauxView : UserControl
{
    private readonly INiveauService _niveauService;

    public NiveauxView()
    {
        InitializeComponent();
        _niveauService = ServicesApplication.Obtenir<INiveauService>();
        Loaded += async (_, _) => await ChargerNiveauxAsync();
    }

    private async Task ChargerNiveauxAsync()
        => DgNiveaux.ItemsSource = await _niveauService.GetAllAsync(actifsUniquement: false);

    private async void BtnNouveauNiveau_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouveauNiveauWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Niveau créé.");
            await ChargerNiveauxAsync();
        }
    }

    private async void BtnDesactiver_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid niveauId })
            return;

        var resultat = await _niveauService.DesactiverAsync(niveauId);
        if (resultat.IsFailure)
            Messages.Erreur(resultat.Error);

        await ChargerNiveauxAsync();
    }

    private async void BtnReactiver_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid niveauId })
            return;

        var resultat = await _niveauService.ReactiverAsync(niveauId);
        if (resultat.IsFailure)
            Messages.Erreur(resultat.Error);

        await ChargerNiveauxAsync();
    }
}
