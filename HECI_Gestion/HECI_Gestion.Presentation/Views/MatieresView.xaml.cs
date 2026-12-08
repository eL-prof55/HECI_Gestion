using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class MatieresView : UserControl
{
    public MatieresView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerMatieresAsync();
    }

    private async Task ChargerMatieresAsync()
        => DgMatieres.ItemsSource = await ServicesApplication.Obtenir<IMatiereService>().GetAllAsync(actifsUniquement: false);

    private async void BtnNouvelleMatiere_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelleMatiereWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Matière créée.");
            await ChargerMatieresAsync();
        }
    }
}
