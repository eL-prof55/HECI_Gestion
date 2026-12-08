using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.AnneesScolaires;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class AnneesScolairesView : UserControl
{
    private readonly IAnneeScolaireService _anneeScolaireService;

    public AnneesScolairesView()
    {
        InitializeComponent();
        _anneeScolaireService = ServicesApplication.Obtenir<IAnneeScolaireService>();

        // Cahier des charges §5 et §6 : la Secrétaire gère les années,
        // seul l'Administrateur peut déverrouiller une année clôturée.
        VisibiliteDeverrouillage = ServicesApplication.UtilisateurConnecte.EstAdministrateur
            ? Visibility.Visible
            : Visibility.Collapsed;
        DataContext = this;

        Loaded += async (_, _) => await ChargerAnneesAsync();
    }

    public Visibility VisibiliteDeverrouillage { get; }

    private async Task ChargerAnneesAsync()
        => DgAnnees.ItemsSource = await _anneeScolaireService.GetAllAsync();

    private async void BtnNouvelleAnnee_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new NouvelleAnneeScolaireWindow { Owner = Window.GetWindow(this) };
        if (fenetre.ShowDialog() == true)
        {
            Messages.Information("Année scolaire créée avec ses deux semestres.");
            await ChargerAnneesAsync();
        }
    }

    private async void BtnActiver_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid anneeId })
            return;

        if (!Messages.Confirmer("Activer cette année ?\n\nL'année actuellement active sera clôturée et verrouillée."))
            return;

        await ExecuterPuisRechargerAsync(_anneeScolaireService.ActiverAsync(anneeId), "Année activée.");
    }

    private async void BtnCloturer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid anneeId })
            return;

        if (!Messages.Confirmer("Clôturer cette année ?\n\nElle sera verrouillée : plus aucune inscription, note ni paiement."))
            return;

        await ExecuterPuisRechargerAsync(_anneeScolaireService.CloturerAsync(anneeId), "Année clôturée.");
    }

    private async void BtnDeverrouiller_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid anneeId })
            return;

        var fenetreMotif = new SaisieMotifWindow(
            "Déverrouiller l'année",
            "Les modifications redeviendront possibles. Le motif est conservé dans le journal d'audit.")
        {
            Owner = Window.GetWindow(this)
        };
        if (fenetreMotif.ShowDialog() != true)
            return;

        await ExecuterPuisRechargerAsync(_anneeScolaireService.DeverrouillerAsync(anneeId, fenetreMotif.Motif), "Année déverrouillée.");
    }

    private async Task ExecuterPuisRechargerAsync(Task<Result> operation, string messageSucces)
    {
        var resultat = await operation;
        if (resultat.IsFailure)
        {
            Messages.Erreur(resultat.Error);
            return;
        }

        Messages.Information(messageSucces);
        await ChargerAnneesAsync();
    }
}
