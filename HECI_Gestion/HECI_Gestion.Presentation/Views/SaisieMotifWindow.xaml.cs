using System.Windows;
using HECI_Gestion.Presentation.Commun;

namespace HECI_Gestion.Presentation.Views;

public partial class SaisieMotifWindow : Window
{
    public SaisieMotifWindow(string titre, string explication)
    {
        InitializeComponent();
        Title = titre;
        TxtTitre.Text = titre;
        TxtExplication.Text = explication;
        Loaded += (_, _) => TxtMotif.Focus();
    }

    public string Motif => TxtMotif.Text.Trim();

    private void BtnConfirmer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Motif))
        {
            Messages.Avertissement("Le motif est obligatoire.");
            return;
        }

        DialogResult = true;
    }
}
