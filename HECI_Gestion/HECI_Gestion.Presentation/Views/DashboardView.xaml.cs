using System.Globalization;
using System.Windows.Controls;
using HECI_Gestion.Application.TableauDeBord;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class DashboardView : UserControl
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    public DashboardView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ChargerDonneesAsync();
    }

    private async Task ChargerDonneesAsync()
    {
        var resume = await ServicesApplication.Obtenir<ITableauDeBordService>().GetResumeAsync();

        TxtNombreEtudiants.Text = resume.NombreEtudiants.ToString("N0", CultureFrancaise);
        TxtNombreInscriptionsActives.Text = resume.NombreInscriptionsActives.ToString("N0", CultureFrancaise);
        TxtTotalPaiementsDuMois.Text = $"{resume.TotalPaiementsDuMois.ToString("N0", CultureFrancaise)} FCFA";
        TxtAnneeActive.Text = resume.LibelleAnneeActive ?? "Aucune";
        DgDernieresInscriptions.ItemsSource = resume.DernieresInscriptions;
    }
}
