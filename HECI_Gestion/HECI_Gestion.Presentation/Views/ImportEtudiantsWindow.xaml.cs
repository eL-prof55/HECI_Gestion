using System.IO;
using System.Windows;
using HECI_Gestion.Application.Etudiants.Import;
using HECI_Gestion.Presentation.Commun;
using Microsoft.Win32;

namespace HECI_Gestion.Presentation.Views;

public partial class ImportEtudiantsWindow : Window
{
    private const long TailleMaximaleDuFichierEnOctets = 10L * 1024 * 1024;

    private ApercuImportEtudiants? _apercu;

    public ImportEtudiantsWindow()
    {
        InitializeComponent();
    }

    /// <summary>Nombre d'étudiants réellement enregistrés, pour que la liste sache s'il faut se recharger.</summary>
    public int NombreEtudiantsImportes { get; private set; }

    private async void BtnTelechargerModele_Click(object sender, RoutedEventArgs e)
    {
        var fenetreEnregistrement = new SaveFileDialog
        {
            Filter = "Classeur Excel (*.xlsx)|*.xlsx",
            FileName = "Modele_import_etudiants.xlsx"
        };
        if (fenetreEnregistrement.ShowDialog(this) != true)
            return;

        try
        {
            var contenuDuModele = ServicesApplication.Obtenir<IModeleImportEtudiantsExcel>().Generer();
            await File.WriteAllBytesAsync(fenetreEnregistrement.FileName, contenuDuModele);
            Messages.Information("Le modèle a été enregistré. Remplissez-le puis choisissez-le avec « Choisir le fichier Excel ».");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Messages.Avertissement("Impossible d'enregistrer le modèle à cet endroit. S'il est ouvert dans Excel, fermez-le.");
        }
    }

    private async void BtnChoisirFichier_Click(object sender, RoutedEventArgs e)
    {
        var fenetreOuverture = new OpenFileDialog { Filter = "Classeur Excel (*.xlsx)|*.xlsx" };
        if (fenetreOuverture.ShowDialog(this) != true)
            return;

        if (new FileInfo(fenetreOuverture.FileName).Length > TailleMaximaleDuFichierEnOctets)
        {
            Messages.Avertissement("Ce fichier dépasse 10 Mo. Découpez-le en plusieurs fichiers.");
            return;
        }

        ViderLApercu();
        TxtNomFichier.Text = Path.GetFileName(fenetreOuverture.FileName);
        BtnChoisirFichier.IsEnabled = false;
        try
        {
            byte[] contenuDuFichier;
            try
            {
                contenuDuFichier = await File.ReadAllBytesAsync(fenetreOuverture.FileName);
            }
            catch (IOException)
            {
                Messages.Avertissement("Impossible de lire le fichier. S'il est ouvert dans Excel, fermez-le puis réessayez.");
                return;
            }

            using var fluxDuFichier = new MemoryStream(contenuDuFichier);
            var resultat = await ServicesApplication.Obtenir<IImportEtudiantsService>().AnalyserAsync(fluxDuFichier);
            if (resultat.IsFailure)
            {
                Messages.Erreur(resultat.Error);
                return;
            }

            AfficherLApercu(resultat.Value);
        }
        finally
        {
            BtnChoisirFichier.IsEnabled = true;
        }
    }

    private void AfficherLApercu(ApercuImportEtudiants apercu)
    {
        _apercu = apercu;
        DgApercu.ItemsSource = apercu.Lignes.OrderBy(ligne => ligne.EstValide).ThenBy(ligne => ligne.NumeroLigneExcel).ToList();

        TxtResume.Text = apercu.NombreLignesEnErreur == 0
            ? $"{apercu.NombreLignesValides} étudiant(s) prêt(s) à être importé(s)."
            : $"{apercu.NombreLignesValides} étudiant(s) prêt(s), {apercu.NombreLignesEnErreur} ligne(s) en erreur (affichées en premier). "
              + "Les lignes en erreur ne seront pas importées : corrigez-les dans Excel puis rechoisissez le fichier, ou importez seulement les lignes prêtes.";
        BandeauResume.Visibility = Visibility.Visible;

        BtnImporter.Content = $"Importer {apercu.NombreLignesValides} étudiant(s)";
        BtnImporter.IsEnabled = apercu.NombreLignesValides > 0;
    }

    private void ViderLApercu()
    {
        _apercu = null;
        DgApercu.ItemsSource = null;
        BandeauResume.Visibility = Visibility.Collapsed;
        BtnImporter.Content = "Importer";
        BtnImporter.IsEnabled = false;
    }

    private async void BtnImporter_Click(object sender, RoutedEventArgs e)
    {
        if (_apercu is null || _apercu.NombreLignesValides == 0)
            return;

        if (!Messages.Confirmer($"Créer {_apercu.NombreLignesValides} étudiant(s) dans l'application ?"))
            return;

        BtnImporter.IsEnabled = false;
        BtnChoisirFichier.IsEnabled = false;
        try
        {
            var bilan = await ServicesApplication.Obtenir<IImportEtudiantsService>().ImporterAsync(_apercu);
            NombreEtudiantsImportes += bilan.NombreEtudiantsImportes;

            if (bilan.LignesRefusees.Count == 0)
            {
                Messages.Information($"{bilan.NombreEtudiantsImportes} étudiant(s) importé(s).");
                DialogResult = true;
                return;
            }

            ViderLApercu();
            DgApercu.ItemsSource = bilan.LignesRefusees;
            TxtResume.Text = $"{bilan.NombreEtudiantsImportes} étudiant(s) importé(s). {bilan.LignesRefusees.Count} ligne(s) refusée(s) au moment de l'enregistrement, listées ci-dessous.";
            BandeauResume.Visibility = Visibility.Visible;
        }
        finally
        {
            BtnChoisirFichier.IsEnabled = true;
        }
    }
}
