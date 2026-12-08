using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Inscriptions;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Application.Semestres;
using HECI_Gestion.Domain.ValueObjects;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class SaisieNotesView : UserControl
{
    private const int NombreMaximumInscriptionsProposees = 5000;
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    public sealed record InscriptionProposee(Guid Id, Guid AnneeScolaireId, string Libelle);

    private readonly INoteService _noteService;
    private List<LigneSaisieNote> _lignes = new();
    private Guid? _inscriptionAffichee;
    private Guid? _semestreAffiche;

    public SaisieNotesView()
    {
        InitializeComponent();
        _noteService = ServicesApplication.Obtenir<INoteService>();
        Loaded += async (_, _) => await ChargerInscriptionsAsync();
    }

    private async Task ChargerInscriptionsAsync()
    {
        var inscriptions = await ServicesApplication.Obtenir<IInscriptionService>().GetRecentesAsync(NombreMaximumInscriptionsProposees);

        CmbInscription.ItemsSource = inscriptions
            .Where(inscription => !inscription.EstAnnulee)
            .Select(inscription => new InscriptionProposee(
                inscription.Id,
                inscription.AnneeScolaireId,
                $"{inscription.Etudiant?.Matricule} - {inscription.Etudiant?.NomComplet} · " +
                $"{inscription.Filiere?.Libelle} {inscription.Niveau?.Libelle} ({inscription.AnneeScolaire?.Libelle})"))
            .ToList();
    }

    private async void CmbInscription_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CmbSemestre.ItemsSource = null;
        if (CmbInscription.SelectedItem is not InscriptionProposee inscription)
            return;

        // Seuls les semestres de l'année de l'inscription sont proposés.
        var semestres = await ServicesApplication.Obtenir<ISemestreService>().GetByAnneeAsync(inscription.AnneeScolaireId);
        CmbSemestre.ItemsSource = semestres;
        if (semestres.Count > 0)
            CmbSemestre.SelectedIndex = 0;
    }

    private async void BtnChargerNotes_Click(object sender, RoutedEventArgs e)
    {
        if (CmbInscription.SelectedValue is not Guid inscriptionId || CmbSemestre.SelectedValue is not Guid semestreId)
        {
            Messages.Avertissement("Choisissez une inscription dans la liste, puis un semestre.");
            return;
        }

        await AfficherFeuilleDeNotesAsync(inscriptionId, semestreId);
    }

    private async Task AfficherFeuilleDeNotesAsync(Guid inscriptionId, Guid semestreId)
    {
        var resultat = await _noteService.GetFeuilleDeNotesAsync(inscriptionId, semestreId);
        if (resultat.IsFailure)
        {
            Messages.Erreur(resultat.Error);
            return;
        }

        var feuille = resultat.Value;
        _inscriptionAffichee = inscriptionId;
        _semestreAffiche = semestreId;
        _lignes = feuille.Lignes.Select(LigneSaisieNote.DepuisLigneFeuille).ToList();
        DgNotes.ItemsSource = _lignes;

        TxtMoyenne.Text = feuille.Lignes.Count == 0
            ? "Aucune matière n'est offerte à cette classe : ajoutez-les dans « Matières offertes »."
            : feuille.Moyenne.HasValue
                ? $"Moyenne du semestre : {feuille.Moyenne.Value.ToString("0.00", CultureFrancaise)} / 20"
                : "Moyenne du semestre : —";

        var estModifiable = !feuille.EstVerrouillee && feuille.Lignes.Count > 0;
        DgNotes.IsReadOnly = !estModifiable;
        BtnEnregistrerNotes.IsEnabled = estModifiable;
        BandeauVerrouillage.Visibility = feuille.EstVerrouillee ? Visibility.Visible : Visibility.Collapsed;
        TxtVerrouillage.Text = "Notes verrouillées : consultation uniquement.";
    }

    private async void BtnEnregistrerNotes_Click(object sender, RoutedEventArgs e)
    {
        if (_inscriptionAffichee is not Guid inscriptionId || _semestreAffiche is not Guid semestreId)
            return;

        DgNotes.CommitEdit(DataGridEditingUnit.Row, true);

        var saisies = new List<SaisieNote>();
        var lignesInvalides = new List<string>();

        foreach (var ligne in _lignes)
        {
            int? noteEnCentiemes = null;
            if (!string.IsNullOrWhiteSpace(ligne.NoteSaisie))
            {
                if (NoteSur20.EssayerLire(ligne.NoteSaisie, out var note))
                    noteEnCentiemes = note!.Centiemes;
                else
                    lignesInvalides.Add($"• {ligne.MatiereLibelle} : « {ligne.NoteSaisie} »");
            }

            saisies.Add(new SaisieNote(ligne.MatiereOfferteId, noteEnCentiemes, ligne.EstAbsent, ligne.Appreciation));
        }

        // Rien n'est enregistré tant qu'une note est invalide : aucune note n'est perdue en silence.
        if (lignesInvalides.Count > 0)
        {
            Messages.Avertissement("Ces notes ne sont pas valides (nombre entre 0 et 20 attendu) :\n\n" +
                                   string.Join("\n", lignesInvalides));
            return;
        }

        BtnEnregistrerNotes.IsEnabled = false;
        try
        {
            var resultat = await _noteService.EnregistrerFeuilleDeNotesAsync(inscriptionId, semestreId, saisies);
            if (resultat.IsFailure)
            {
                Messages.Erreur(resultat.Error);
                return;
            }

            Messages.Information(resultat.Value == 0
                ? "Aucune modification à enregistrer."
                : $"{resultat.Value} note(s) enregistrée(s).");
        }
        finally
        {
            BtnEnregistrerNotes.IsEnabled = true;
        }

        await AfficherFeuilleDeNotesAsync(inscriptionId, semestreId);
    }
}
