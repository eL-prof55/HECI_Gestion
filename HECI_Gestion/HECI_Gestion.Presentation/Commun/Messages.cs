using System.Windows;
using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Presentation.Commun;

public static class Messages
{
    private const string NomApplication = "HECI Gestion";

    public static void Information(string message)
        => MessageBox.Show(message, NomApplication, MessageBoxButton.OK, MessageBoxImage.Information);

    public static void Avertissement(string message)
        => MessageBox.Show(message, NomApplication, MessageBoxButton.OK, MessageBoxImage.Warning);

    public static void Erreur(Error erreur)
        => MessageBox.Show(erreur.Message, NomApplication, MessageBoxButton.OK, MessageBoxImage.Warning);

    public static bool Confirmer(string question)
        => MessageBox.Show(question, NomApplication, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    /// <summary>Message générique : le détail technique part dans le journal, pas à l'écran.</summary>
    public static void ErreurInattendue()
        => MessageBox.Show(
            "Une erreur inattendue s'est produite. L'opération n'a pas été effectuée.\n" +
            "Le détail a été enregistré dans le journal de l'application.",
            NomApplication, MessageBoxButton.OK, MessageBoxImage.Error);
}
