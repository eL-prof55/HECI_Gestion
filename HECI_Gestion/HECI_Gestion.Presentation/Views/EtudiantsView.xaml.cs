using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class EtudiantsView : UserControl
{
    private readonly IEtudiantService _etudiantService;
    private readonly DispatcherTimer _delaiAvantRecherche;
    private int _numeroDerniereRecherche;
    private int _numeroPageDemandee = 1;

    public EtudiantsView()
    {
        InitializeComponent();
        _etudiantService = ServicesApplication.Obtenir<IEtudiantService>();

        // La recherche part 300 ms après la dernière frappe, pas à chaque touche.
        _delaiAvantRecherche = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _delaiAvantRecherche.Tick += async (_, _) =>
        {
            _delaiAvantRecherche.Stop();
            _numeroPageDemandee = 1;
            await ChargerEtudiantsAsync();
        };

        BarrePaginationEtudiants.PageDemandee += async (_, numeroPage) =>
        {
            _numeroPageDemandee = numeroPage;
            await ChargerEtudiantsAsync();
        };

        TxtRecherche.TextChanged += (_, _) =>
        {
            TxtIndicationRecherche.Visibility = string.IsNullOrEmpty(TxtRecherche.Text) ? Visibility.Visible : Visibility.Collapsed;
            _delaiAvantRecherche.Stop();
            _delaiAvantRecherche.Start();
        };

        Loaded += async (_, _) => await ChargerEtudiantsAsync();
        Unloaded += (_, _) => _delaiAvantRecherche.Stop();
    }

    private async Task ChargerEtudiantsAsync()
    {
        var numeroRecherche = ++_numeroDerniereRecherche;
        var page = await _etudiantService.RechercherParPageAsync(TxtRecherche.Text, _numeroPageDemandee, Pagination.TailleDePageParDefaut);

        // Une recherche plus récente a été lancée entre-temps : on ignore ce résultat périmé.
        if (numeroRecherche != _numeroDerniereRecherche)
            return;

        _numeroPageDemandee = page.NumeroPage;
        DgEtudiants.ItemsSource = page.Elements;
        BarrePaginationEtudiants.Afficher(page);
    }

    private async void BtnNouvelEtudiant_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new FormulaireEtudiantWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Étudiant enregistré.");
            await ChargerEtudiantsAsync();
        }
    }

    private async void BtnImporterEtudiants_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new ImportEtudiantsWindow { Owner = Window.GetWindow(this) };
        fenetre.ShowDialog();

        if (fenetre.NombreEtudiantsImportes > 0)
        {
            _numeroPageDemandee = 1;
            await ChargerEtudiantsAsync();
        }
    }

    private void DgEtudiants_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DgEtudiants.SelectedItem is Etudiant etudiant && Window.GetWindow(this) is MainWindow fenetrePrincipale)
            fenetrePrincipale.OuvrirFicheEtudiant(etudiant.Id);
    }
}
