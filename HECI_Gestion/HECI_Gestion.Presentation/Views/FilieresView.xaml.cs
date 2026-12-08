using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Filieres;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class FilieresView : UserControl
{
    private readonly IFiliereService _filiereService;

    public FilieresView()
    {
        InitializeComponent();
        _filiereService = ServicesApplication.Obtenir<IFiliereService>();
        Loaded += async (_, _) => await ChargerFilieresAsync();
    }

    private async Task ChargerFilieresAsync()
        => DgFilieres.ItemsSource = await _filiereService.GetAllAsync(actifsUniquement: false);

    private async void BtnNouvelleFiliere_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelleFiliereWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Filière créée.");
            await ChargerFilieresAsync();
        }
    }

    private async void BtnDesactiver_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid filiereId })
            return;

        var resultat = await _filiereService.DesactiverAsync(filiereId);
        if (resultat.IsFailure)
            Messages.Erreur(resultat.Error);

        await ChargerFilieresAsync();
    }

    private async void BtnReactiver_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid filiereId })
            return;

        var resultat = await _filiereService.ReactiverAsync(filiereId);
        if (resultat.IsFailure)
            Messages.Erreur(resultat.Error);

        await ChargerFilieresAsync();
    }
}
