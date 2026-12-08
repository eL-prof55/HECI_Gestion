using HECI_Gestion.Application.Etudiants;
using HECI_Gestion.Application.Tests.Doublures;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.Tests.Etudiants;

public class RechercheParPageTests
{
    private readonly DepotEtudiantsEnMemoire _depotEtudiants = new();
    private readonly EtudiantService _service;

    public RechercheParPageTests()
    {
        _service = new EtudiantService(_depotEtudiants, new AuditEnMemoire(), new HorlogeFixe(), UtilisateurConnecteDeTest.Secretaire());
        for (var numero = 1; numero <= 30; numero++)
            _depotEtudiants.Etudiants.Add(Etudiant.Creer($"HEC-{numero:000}", $"Nom{numero:000}", "Prénom", "M"));
    }

    [Fact]
    public async Task DeuxiemePage_RenvoieLesElementsSuivantsEtLeTotal()
    {
        var page = await _service.RechercherParPageAsync(null, 2, 25);

        Assert.Equal(30, page.NombreTotal);
        Assert.Equal(5, page.Elements.Count);
        Assert.Equal("NOM026", page.Elements[0].Nom);
    }

    [Fact]
    public async Task PageTropGrande_RenvoieLaDernierePage()
    {
        var page = await _service.RechercherParPageAsync(null, 10, 25);

        Assert.Equal(2, page.NumeroPage);
        Assert.Equal(5, page.Elements.Count);
    }

    [Fact]
    public async Task LeTotalTientCompteDeLaRecherche()
    {
        var page = await _service.RechercherParPageAsync("nom01", 1, 25);

        Assert.Equal(10, page.NombreTotal);
    }
}
