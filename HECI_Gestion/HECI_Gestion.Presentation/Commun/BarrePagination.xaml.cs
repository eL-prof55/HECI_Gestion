using System.Windows;
using System.Windows.Controls;
using HECI_Gestion.Application.Common;

namespace HECI_Gestion.Presentation.Commun;

public partial class BarrePagination : UserControl
{
    private int _numeroPageAffichee = 1;

    public BarrePagination()
    {
        InitializeComponent();
        Afficher(new PageDeResultats<object>(Array.Empty<object>(), 1, Pagination.TailleDePageParDefaut, 0));
    }

    /// <summary>Déclenché avec le numéro de la page que l'utilisateur veut voir.</summary>
    public event EventHandler<int>? PageDemandee;

    public void Afficher<T>(PageDeResultats<T> page)
    {
        _numeroPageAffichee = page.NumeroPage;
        TxtNumeroPage.Text = $"Page {page.NumeroPage} sur {page.NombreDePages}";
        TxtElementsAffiches.Text = page.NombreTotal == 0
            ? "Aucun résultat"
            : $"{page.PremierElementAffiche} à {page.DernierElementAffiche} sur {page.NombreTotal} résultat(s)";
        BtnPagePrecedente.IsEnabled = page.APagePrecedente;
        BtnPageSuivante.IsEnabled = page.APageSuivante;
    }

    private void BtnPagePrecedente_Click(object sender, RoutedEventArgs e) => PageDemandee?.Invoke(this, _numeroPageAffichee - 1);

    private void BtnPageSuivante_Click(object sender, RoutedEventArgs e) => PageDemandee?.Invoke(this, _numeroPageAffichee + 1);
}
