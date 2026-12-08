using System.IO.Compression;
using System.Xml.Linq;
using HECI_Gestion.Application.Finances;
using HECI_Gestion.Domain.Enums;
using HECI_Gestion.Domain.Services;
using HECI_Gestion.Infrastructure.Excel;

namespace HECI_Gestion.Infrastructure.Tests.Excel;

public class ExportImpayesExcelTests
{
    private static readonly XNamespace EspaceTableur = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    private static LigneSituationFinanciere Ligne(string matricule, string nom, int? attendu, int paye) => new(
        Guid.NewGuid(), Guid.NewGuid(), matricule, nom, "Prénoms", "699000000",
        "Commerce", "Gestion", "Licence 1", "2026-2027", StatutInscription.Active,
        new SituationFinanciere(attendu, paye));

    private static ResultatSituationFinanciere ResultatDeDeuxLignes() => new(
        new[] { Ligne("HEC-001", "Mbarga", 300000, 100000), Ligne("HEC-002", "=1+1", null, 0) },
        300000, 100000, 200000);

    private static Dictionary<string, XElement> CellulesDeLaFeuille(byte[] contenu)
    {
        using var archive = new ZipArchive(new MemoryStream(contenu), ZipArchiveMode.Read);
        using var fluxFeuille = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        return XDocument.Load(fluxFeuille).Descendants(EspaceTableur + "c")
            .ToDictionary(cellule => (string)cellule.Attribute("r")!);
    }

    private static string? Valeur(XElement cellule)
        => cellule.Element(EspaceTableur + "v")?.Value ?? cellule.Descendants(EspaceTableur + "t").FirstOrDefault()?.Value;

    [Fact]
    public void Classeur_ContientLesPartiesObligatoiresDUnFichierXlsx()
    {
        var contenu = new ExportImpayesExcel().Generer(ResultatDeDeuxLignes(), "Année : 2026-2027", new DateTime(2026, 12, 4, 10, 30, 0));

        using var archive = new ZipArchive(new MemoryStream(contenu), ZipArchiveMode.Read);
        var chemins = archive.Entries.Select(entree => entree.FullName).ToHashSet();

        Assert.Contains("[Content_Types].xml", chemins);
        Assert.Contains("_rels/.rels", chemins);
        Assert.Contains("xl/workbook.xml", chemins);
        Assert.Contains("xl/_rels/workbook.xml.rels", chemins);
        Assert.Contains("xl/styles.xml", chemins);
        Assert.Contains("xl/worksheets/sheet1.xml", chemins);
    }

    [Fact]
    public void LignesEtTotaux_SontEcritsAuBonEndroit_LesMontantsEnNombres()
    {
        var cellules = CellulesDeLaFeuille(new ExportImpayesExcel().Generer(ResultatDeDeuxLignes(), "Filtres", DateTime.Now));

        Assert.Equal("Matricule", Valeur(cellules["A5"]));
        Assert.Equal("HEC-001", Valeur(cellules["A6"]));
        Assert.Equal("300000", Valeur(cellules["H6"]));
        Assert.Null(cellules["H6"].Attribute("t"));
        Assert.Equal("200000", Valeur(cellules["J6"]));
        Assert.Equal("Partiel", Valeur(cellules["L6"]));
        Assert.Equal("Tarif non défini", Valeur(cellules["L7"]));
        Assert.Equal("TOTAL", Valeur(cellules["A8"]));
        Assert.Equal("200000", Valeur(cellules["J8"]));
    }

    [Fact]
    public void TexteCommencantParEgal_EstEcritCommeTexteEtJamaisCommeFormule()
    {
        var cellules = CellulesDeLaFeuille(new ExportImpayesExcel().Generer(ResultatDeDeuxLignes(), "Filtres", DateTime.Now));

        Assert.Equal("inlineStr", (string?)cellules["B7"].Attribute("t"));
        Assert.Equal("=1+1", Valeur(cellules["B7"]));
        Assert.Empty(cellules.Values.Where(cellule => cellule.Element(EspaceTableur + "f") is not null));
    }

    [Theory]
    [InlineData(0, "A")]
    [InlineData(11, "L")]
    [InlineData(25, "Z")]
    [InlineData(26, "AA")]
    [InlineData(27, "AB")]
    public void NomDeColonne_SuitLaNotationExcel(int indexColonne, string nomAttendu)
    {
        Assert.Equal(nomAttendu, ClasseurExcel.NomDeColonne(indexColonne));
    }
}
