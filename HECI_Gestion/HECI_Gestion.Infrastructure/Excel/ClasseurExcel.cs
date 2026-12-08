using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace HECI_Gestion.Infrastructure.Excel;

/// <summary>Numéros de style définis dans styles.xml (l'ordre compte).</summary>
public enum StyleCelluleExcel
{
    Normal = 0,
    EnTete = 1,
    Montant = 2,
    MontantGras = 3,
    Titre = 4,
    TexteGras = 5
}

public sealed record CelluleExcel(string? Texte, long? Nombre, StyleCelluleExcel Style)
{
    public static CelluleExcel DeTexte(string? texte, StyleCelluleExcel style = StyleCelluleExcel.Normal) => new(texte ?? string.Empty, null, style);
    public static CelluleExcel DeMontant(long? montant, StyleCelluleExcel style = StyleCelluleExcel.Montant) => new(null, montant, style);
    public static CelluleExcel Vide() => new(string.Empty, null, StyleCelluleExcel.Normal);
}

public sealed class FeuilleExcel
{
    public FeuilleExcel(string nom, IReadOnlyList<double> largeursColonnes)
    {
        Nom = nom;
        LargeursColonnes = largeursColonnes;
    }

    public string Nom { get; }
    public IReadOnlyList<double> LargeursColonnes { get; }
    public List<IReadOnlyList<CelluleExcel>> Lignes { get; } = new();
    public int? NumeroLigneAFiger { get; set; }

    public void AjouterLigne(params CelluleExcel[] cellules) => Lignes.Add(cellules);
}

/// <summary>
/// Écrit un fichier .xlsx (Office Open XML) avec une seule feuille, sans bibliothèque externe.
/// Le texte est écrit en chaîne en ligne : il n'est jamais interprété comme une formule.
/// </summary>
public static class ClasseurExcel
{
    private static readonly XNamespace EspaceTableur = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace EspaceRelations = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace EspacePaquet = "http://schemas.openxmlformats.org/package/2006/relationships";
    private static readonly char[] CaracteresInterditsDansUnNomDeFeuille = { '[', ']', ':', '*', '?', '/', '\\' };
    private static readonly XNamespace EspaceTypes = "http://schemas.openxmlformats.org/package/2006/content-types";

    public static byte[] Ecrire(FeuilleExcel feuille)
    {
        using var flux = new MemoryStream();
        using (var archive = new ZipArchive(flux, ZipArchiveMode.Create, leaveOpen: true))
        {
            AjouterFichier(archive, "[Content_Types].xml", CreerTypesDeContenu());
            AjouterFichier(archive, "_rels/.rels", CreerRelationsDuPaquet());
            AjouterFichier(archive, "xl/workbook.xml", CreerClasseur(feuille.Nom));
            AjouterFichier(archive, "xl/_rels/workbook.xml.rels", CreerRelationsDuClasseur());
            AjouterFichier(archive, "xl/styles.xml", CreerStyles());
            AjouterFichier(archive, "xl/worksheets/sheet1.xml", CreerFeuille(feuille));
        }

        return flux.ToArray();
    }

    public static string NomDeColonne(int indexColonne)
    {
        var nom = string.Empty;
        var numero = indexColonne + 1;
        while (numero > 0)
        {
            var reste = (numero - 1) % 26;
            nom = (char)('A' + reste) + nom;
            numero = (numero - 1) / 26;
        }

        return nom;
    }

    private static void AjouterFichier(ZipArchive archive, string chemin, XDocument document)
    {
        var entree = archive.CreateEntry(chemin, CompressionLevel.Optimal);
        using var fluxEntree = entree.Open();
        using var ecrivain = new StreamWriter(fluxEntree, new UTF8Encoding(false));
        document.Save(ecrivain, SaveOptions.DisableFormatting);
    }

    private static XDocument CreerTypesDeContenu() => new(new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(EspaceTypes + "Types",
            new XElement(EspaceTypes + "Default", new XAttribute("Extension", "rels"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
            new XElement(EspaceTypes + "Default", new XAttribute("Extension", "xml"),
                new XAttribute("ContentType", "application/xml")),
            new XElement(EspaceTypes + "Override", new XAttribute("PartName", "/xl/workbook.xml"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml")),
            new XElement(EspaceTypes + "Override", new XAttribute("PartName", "/xl/worksheets/sheet1.xml"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml")),
            new XElement(EspaceTypes + "Override", new XAttribute("PartName", "/xl/styles.xml"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"))));

    private static XDocument CreerRelationsDuPaquet() => new(new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(EspacePaquet + "Relationships",
            new XElement(EspacePaquet + "Relationship", new XAttribute("Id", "rId1"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"),
                new XAttribute("Target", "xl/workbook.xml"))));

    private static XDocument CreerClasseur(string nomFeuille) => new(new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(EspaceTableur + "workbook",
            new XAttribute(XNamespace.Xmlns + "r", EspaceRelations),
            new XElement(EspaceTableur + "sheets",
                new XElement(EspaceTableur + "sheet",
                    new XAttribute("name", NomDeFeuilleValide(nomFeuille)),
                    new XAttribute("sheetId", 1),
                    new XAttribute(EspaceRelations + "id", "rId1")))));

    private static XDocument CreerRelationsDuClasseur() => new(new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(EspacePaquet + "Relationships",
            new XElement(EspacePaquet + "Relationship", new XAttribute("Id", "rId1"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"),
                new XAttribute("Target", "worksheets/sheet1.xml")),
            new XElement(EspacePaquet + "Relationship", new XAttribute("Id", "rId2"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"),
                new XAttribute("Target", "styles.xml"))));

    private static XDocument CreerStyles()
    {
        XElement Police(bool gras, int taille, string couleur) => new(EspaceTableur + "font",
            gras ? new XElement(EspaceTableur + "b") : null,
            new XElement(EspaceTableur + "sz", new XAttribute("val", taille)),
            new XElement(EspaceTableur + "color", new XAttribute("rgb", couleur)),
            new XElement(EspaceTableur + "name", new XAttribute("val", "Calibri")));

        XElement Remplissage(string? couleur) => couleur is null
            ? new XElement(EspaceTableur + "fill", new XElement(EspaceTableur + "patternFill", new XAttribute("patternType", "none")))
            : new XElement(EspaceTableur + "fill", new XElement(EspaceTableur + "patternFill", new XAttribute("patternType", "solid"),
                new XElement(EspaceTableur + "fgColor", new XAttribute("rgb", couleur))));

        XElement FormatDeCellule(int numeroFormat, int numeroPolice, int numeroRemplissage) => new(EspaceTableur + "xf",
            new XAttribute("numFmtId", numeroFormat), new XAttribute("fontId", numeroPolice),
            new XAttribute("fillId", numeroRemplissage), new XAttribute("borderId", 0),
            numeroFormat != 0 ? new XAttribute("applyNumberFormat", 1) : null,
            numeroPolice != 0 ? new XAttribute("applyFont", 1) : null,
            numeroRemplissage != 0 ? new XAttribute("applyFill", 1) : null);

        const int FormatMilliers = 3;
        const string BleuMarine = "FF011A52";

        return new XDocument(new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(EspaceTableur + "styleSheet",
                new XElement(EspaceTableur + "fonts", new XAttribute("count", 4),
                    Police(false, 11, "FF000000"),
                    Police(true, 11, "FFFFFFFF"),
                    Police(true, 11, "FF000000"),
                    Police(true, 14, BleuMarine)),
                new XElement(EspaceTableur + "fills", new XAttribute("count", 3),
                    Remplissage(null),
                    new XElement(EspaceTableur + "fill", new XElement(EspaceTableur + "patternFill", new XAttribute("patternType", "gray125"))),
                    Remplissage(BleuMarine)),
                new XElement(EspaceTableur + "borders", new XAttribute("count", 1),
                    new XElement(EspaceTableur + "border",
                        new XElement(EspaceTableur + "left"), new XElement(EspaceTableur + "right"),
                        new XElement(EspaceTableur + "top"), new XElement(EspaceTableur + "bottom"),
                        new XElement(EspaceTableur + "diagonal"))),
                new XElement(EspaceTableur + "cellStyleXfs", new XAttribute("count", 1),
                    new XElement(EspaceTableur + "xf", new XAttribute("numFmtId", 0), new XAttribute("fontId", 0),
                        new XAttribute("fillId", 0), new XAttribute("borderId", 0))),
                new XElement(EspaceTableur + "cellXfs", new XAttribute("count", 6),
                    FormatDeCellule(0, 0, 0),
                    FormatDeCellule(0, 1, 2),
                    FormatDeCellule(FormatMilliers, 0, 0),
                    FormatDeCellule(FormatMilliers, 2, 0),
                    FormatDeCellule(0, 3, 0),
                    FormatDeCellule(0, 2, 0)),
                new XElement(EspaceTableur + "cellStyles", new XAttribute("count", 1),
                    new XElement(EspaceTableur + "cellStyle", new XAttribute("name", "Normal"),
                        new XAttribute("xfId", 0), new XAttribute("builtinId", 0)))));
    }

    private static XDocument CreerFeuille(FeuilleExcel feuille)
    {
        var colonnes = new XElement(EspaceTableur + "cols",
            feuille.LargeursColonnes.Select((largeur, index) => new XElement(EspaceTableur + "col",
                new XAttribute("min", index + 1), new XAttribute("max", index + 1),
                new XAttribute("width", largeur.ToString(CultureInfo.InvariantCulture)),
                new XAttribute("customWidth", 1))));

        var lignes = feuille.Lignes.Select((cellules, indexLigne) =>
        {
            var numeroLigne = indexLigne + 1;
            return new XElement(EspaceTableur + "row", new XAttribute("r", numeroLigne),
                cellules.Select((cellule, indexColonne) => CreerCellule(cellule, $"{NomDeColonne(indexColonne)}{numeroLigne}")));
        });

        XElement? vues = null;
        if (feuille.NumeroLigneAFiger is int numeroLigneAFiger)
        {
            vues = new XElement(EspaceTableur + "sheetViews",
                new XElement(EspaceTableur + "sheetView", new XAttribute("workbookViewId", 0),
                    new XElement(EspaceTableur + "pane",
                        new XAttribute("ySplit", numeroLigneAFiger),
                        new XAttribute("topLeftCell", $"A{numeroLigneAFiger + 1}"),
                        new XAttribute("activePane", "bottomLeft"),
                        new XAttribute("state", "frozen"))));
        }

        return new XDocument(new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(EspaceTableur + "worksheet",
                new XElement(EspaceTableur + "sheetPr", new XElement(EspaceTableur + "pageSetUpPr", new XAttribute("fitToPage", 1))),
                vues,
                colonnes,
                new XElement(EspaceTableur + "sheetData", lignes),
                new XElement(EspaceTableur + "pageMargins",
                    new XAttribute("left", "0.4"), new XAttribute("right", "0.4"),
                    new XAttribute("top", "0.5"), new XAttribute("bottom", "0.5"),
                    new XAttribute("header", "0.3"), new XAttribute("footer", "0.3")),
                new XElement(EspaceTableur + "pageSetup",
                    new XAttribute("paperSize", 9),
                    new XAttribute("orientation", "landscape"),
                    new XAttribute("fitToWidth", 1),
                    new XAttribute("fitToHeight", 0))));
    }

    private static XElement CreerCellule(CelluleExcel cellule, string reference)
    {
        var element = new XElement(EspaceTableur + "c", new XAttribute("r", reference), new XAttribute("s", (int)cellule.Style));

        if (cellule.Nombre is long nombre)
        {
            element.Add(new XElement(EspaceTableur + "v", nombre.ToString(CultureInfo.InvariantCulture)));
            return element;
        }

        if (string.IsNullOrEmpty(cellule.Texte))
            return element;

        element.Add(new XAttribute("t", "inlineStr"),
            new XElement(EspaceTableur + "is",
                new XElement(EspaceTableur + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), SansCaracteresInterdits(cellule.Texte))));
        return element;
    }

    private static string SansCaracteresInterdits(string texte)
        => new(texte.Where(caractere => caractere is '\t' or '\n' or '\r' || caractere >= ' ').ToArray());

    private static string NomDeFeuilleValide(string nom)
    {
        var nomNettoye = new string(nom.Where(caractere => !CaracteresInterditsDansUnNomDeFeuille.Contains(caractere)).ToArray()).Trim();
        if (nomNettoye.Length == 0)
            nomNettoye = "Feuille1";
        return nomNettoye.Length > 31 ? nomNettoye[..31] : nomNettoye;
    }
}
