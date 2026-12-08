using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Presentation.Commun;
using HECI_Gestion.Presentation.Views;

namespace HECI_Gestion.Presentation;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        AfficherUtilisateurConnecte();
        TxtDateDuJour.Text = DateTime.Today.ToString("dddd d MMMM yyyy", CultureInfo.GetCultureInfo("fr-FR"));

        MenuTableauDeBord.IsChecked = true;
        AfficherPage("Tableau de bord", "Vue d'ensemble de l'établissement", new DashboardView());
    }

    public void AfficherPage(string titre, string sousTitre, UserControl page)
    {
        TxtTitrePage.Text = titre;
        TxtSousTitrePage.Text = sousTitre;
        MainContent.Content = page;
    }

    public void OuvrirFicheEtudiant(Guid etudiantId)
    {
        MenuEtudiants.IsChecked = true;
        AfficherPage("Fiche étudiant", "Informations, scolarité et situation financière",
            new FicheEtudiantView(etudiantId, RetourALaListeDesEtudiants));
    }

    private void RetourALaListeDesEtudiants()
        => AfficherPage("Étudiants", "Rechercher, ajouter et consulter les étudiants", new EtudiantsView());

    private void AfficherUtilisateurConnecte()
    {
        var utilisateurConnecte = ServicesApplication.UtilisateurConnecte;
        var nom = utilisateurConnecte.UserName ?? "Utilisateur";

        TxtNomUtilisateurConnecte.Text = nom;
        TxtRoleUtilisateurConnecte.Text = utilisateurConnecte.EstAdministrateur ? "Administrateur" : "Secrétaire";
        TxtInitialesUtilisateur.Text = CalculerInitiales(nom);

        MenuUtilisateurs.Visibility = utilisateurConnecte.EstAdministrateur ? Visibility.Visible : Visibility.Collapsed;
    }

    private static string CalculerInitiales(string nomComplet)
    {
        var initiales = nomComplet
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(mot => char.ToUpperInvariant(mot[0]));
        return string.Concat(initiales);
    }

    private void MenuTableauDeBord_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Tableau de bord", "Vue d'ensemble de l'établissement", new DashboardView());

    private void MenuEtudiants_Click(object sender, RoutedEventArgs e)
        => RetourALaListeDesEtudiants();

    private void MenuInscriptions_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Inscriptions", "Inscriptions et réinscriptions par année scolaire", new InscriptionsView());

    private void MenuSaisieNotes_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Saisie des notes", "Notes par étudiant et par semestre", new SaisieNotesView());

    private void MenuPaiements_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Paiements", "Encaissements des frais de scolarité", new PaiementsView());

    private void MenuImpayes_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Impayés et soldes", "Situation financière des étudiants, avec filtres combinables", new ImpayesView());

    private void MenuTarifs_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Tarifs de scolarité", "Montants par année, niveau, filière ou Panthéon", new TarifsView());

    private void MenuAnneesScolaires_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Années scolaires", "Création, activation et clôture des années", new AnneesScolairesView());

    private void MenuFilieres_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Filières", "Filières proposées dans chaque Panthéon", new FilieresView());

    private void MenuNiveaux_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Niveaux", "Niveaux d'études et leur ordre", new NiveauxView());

    private void MenuMatieres_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Matières", "Catalogue des matières enseignées", new MatieresView());

    private void MenuMatieresOffertes_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Matières offertes", "Matières et coefficients par classe et par année", new MatieresOffertesView());

    private void MenuUtilisateurs_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Utilisateurs", "Comptes autorisés à utiliser l'application", new UtilisateursView());

    private void MenuParametres_Click(object sender, RoutedEventArgs e)
        => AfficherPage("Paramètres", "Mon compte et sauvegarde des données", new ParametresView());

    private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
    {
        if (Messages.Confirmer("Voulez-vous fermer votre session ?"))
            ((App)System.Windows.Application.Current).SeDeconnecter(this);
    }
}
