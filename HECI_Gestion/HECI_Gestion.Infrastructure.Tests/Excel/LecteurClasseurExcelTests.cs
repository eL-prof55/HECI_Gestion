using System.IO.Compression;
using System.Text;
using HECI_Gestion.Application.Etudiants.Import;
using HECI_Gestion.Infrastructure.Excel;

namespace HECI_Gestion.Infrastructure.Tests.Excel;

public class LecteurClasseurExcelTests
{
    private const string EnTeteTableur = "xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"";

    /// <summary>Fichier construit comme Excel l'enregistre : textes partagés, feuille nommée autrement que sheet1.</summary>
    private static MemoryStream ClasseurCommeExcel(string donneesDeLaFeuille, string? textesPartages = null, string? debutDeFeuille = null)
    {
        var flux = new MemoryStream();
        using (var archive = new ZipArchive(flux, ZipArchiveMode.Create, leaveOpen: true))
        {
            void Ecrire(string chemin, string contenu)
            {
                using var ecrivain = new StreamWriter(archive.CreateEntry(chemin).Open(), new UTF8Encoding(false));
                ecrivain.Write(contenu);
            }

            Ecrire("xl/workbook.xml",
                $"<workbook {EnTeteTableur} xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheets><sheet name=\"Liste\" sheetId=\"3\" r:id=\"rId7\"/></sheets></workbook>");
            Ecrire("xl/_rels/workbook.xml.rels",
                "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId7\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/feuille_etudiants.xml\"/>"
                + "</Relationships>");
            if (textesPartages is not null)
                Ecrire("xl/sharedStrings.xml", $"<sst {EnTeteTableur}>{textesPartages}</sst>");
            Ecrire("xl/worksheets/feuille_etudiants.xml",
                $"{debutDeFeuille}<worksheet {EnTeteTableur}><sheetData>{donneesDeLaFeuille}</sheetData></worksheet>");
        }

        flux.Position = 0;
        return flux;
    }

    [Fact]
    public void TextesPartages_TexteEnrichi_NombresEtCellulesSautees_SontLusALaBonnePlace()
    {
        var fichier = ClasseurCommeExcel(
            "<row r=\"1\"><c r=\"A1\" t=\"s\"><v>0</v></c><c r=\"C1\" t=\"s\"><v>1</v></c></row>"
            + "<row r=\"3\"><c r=\"A3\" t=\"inlineStr\"><is><t>HEC-001</t></is></c><c r=\"B3\"><v>699000001</v></c><c r=\"C3\"><v>38353</v></c></row>",
            "<si><t>Matricule</t></si><si><r><t>Date de </t></r><r><t>naissance</t></r></si>");

        var lignes = new LecteurClasseurExcel().LirePremiereFeuille(fichier);

        Assert.Equal(3, lignes.Count);
        Assert.Equal(new[] { "Matricule", "", "Date de naissance" }, lignes[0]);
        Assert.Empty(lignes[1]);
        Assert.Equal(new[] { "HEC-001", "699000001", "38353" }, lignes[2]);
    }

    [Fact]
    public void FichierAvecDeclarationDEntiteExterne_EstRefuse()
    {
        var fichier = ClasseurCommeExcel(
            "<row r=\"1\"><c r=\"A1\" t=\"inlineStr\"><is><t>&xxe;</t></is></c></row>",
            debutDeFeuille: "<?xml version=\"1.0\"?><!DOCTYPE worksheet [<!ENTITY xxe SYSTEM \"file:///etc/passwd\">]>");

        Assert.Throws<InvalidDataException>(() => new LecteurClasseurExcel().LirePremiereFeuille(fichier));
    }

    [Fact]
    public void FichierQuiNEstPasUnXlsx_EstRefuseAvecUnMessageClair()
    {
        var fichierTexte = new MemoryStream(Encoding.UTF8.GetBytes("Matricule;Nom;Prénoms;Sexe"));

        var erreur = Assert.Throws<InvalidDataException>(() => new LecteurClasseurExcel().LirePremiereFeuille(fichierTexte));

        Assert.Contains(".xlsx", erreur.Message);
    }

    [Fact]
    public void ModeleGenereParLApplication_SeRelitAvecLesTitresALaLigne4()
    {
        var modele = new ModeleImportEtudiantsExcel().Generer();

        var lignes = new LecteurClasseurExcel().LirePremiereFeuille(new MemoryStream(modele));

        Assert.Equal(ColonnesImportEtudiants.ColonnesDuModele.Select(colonne => colonne.TitreDansLeModele), lignes[ModeleImportEtudiantsExcel.NumeroLigneDesTitres - 1]);
    }

    [Theory]
    [InlineData("A1", 0)]
    [InlineData("L7", 11)]
    [InlineData("Z9", 25)]
    [InlineData("AA3", 26)]
    public void IndexDeColonne_LitLaReferenceExcel(string reference, int indexAttendu)
    {
        Assert.Equal(indexAttendu, LecteurClasseurExcel.IndexDeColonne(reference));
    }
}
