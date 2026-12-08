using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
using HECI_Gestion.Application.Common;

namespace HECI_Gestion.Infrastructure.Excel;

/// <summary>
/// Lit la première feuille d'un fichier .xlsx sans bibliothèque externe.
/// Protections : DTD interdites (pas d'entités XML externes) et taille décompressée limitée (pas de « bombe zip »).
/// </summary>
public sealed class LecteurClasseurExcel : ILecteurFichierExcel
{
    public const long TailleMaximaleDecompresseeParPartie = 50L * 1024 * 1024;
    public const int NombreMaximumDeLignesLues = 20000;
    public const int NombreMaximumDeColonnesLues = 100;

    private const string MessageFichierInvalide =
        "Ce fichier n'est pas un classeur Excel .xlsx lisible. Dans Excel, faites « Enregistrer sous » et choisissez « Classeur Excel (*.xlsx) ».";

    private static readonly XNamespace EspaceTableur = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace EspaceRelations = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace EspacePaquet = "http://schemas.openxmlformats.org/package/2006/relationships";

    public IReadOnlyList<IReadOnlyList<string>> LirePremiereFeuille(Stream contenuDuFichier)
    {
        try
        {
            using var archive = new ZipArchive(contenuDuFichier, ZipArchiveMode.Read, leaveOpen: true);

            var cheminDeLaPremiereFeuille = TrouverCheminDeLaPremiereFeuille(archive);
            var textesPartages = LireTextesPartages(archive);
            var feuille = ChargerXml(archive, cheminDeLaPremiereFeuille)
                ?? throw new ErreurDeLectureExpliquee(MessageFichierInvalide);

            return LireLignes(feuille, textesPartages);
        }
        catch (ErreurDeLectureExpliquee erreurExpliquee)
        {
            throw new InvalidDataException(erreurExpliquee.Message);
        }
        catch (Exception exception) when (exception is InvalidDataException or XmlException or IOException)
        {
            throw new InvalidDataException(MessageFichierInvalide, exception);
        }
    }

    /// <summary>Erreur dont le message est déjà clair pour l'utilisateur : il est transmis tel quel.</summary>
    private sealed class ErreurDeLectureExpliquee(string message) : Exception(message);

    private static string TrouverCheminDeLaPremiereFeuille(ZipArchive archive)
    {
        var classeur = ChargerXml(archive, "xl/workbook.xml") ?? throw new ErreurDeLectureExpliquee(MessageFichierInvalide);
        var premiereFeuille = classeur.Descendants(EspaceTableur + "sheet").FirstOrDefault()
            ?? throw new ErreurDeLectureExpliquee("Ce fichier Excel ne contient aucune feuille.");
        var identifiantRelation = (string?)premiereFeuille.Attribute(EspaceRelations + "id");

        var relations = ChargerXml(archive, "xl/_rels/workbook.xml.rels");
        var cible = relations?.Descendants(EspacePaquet + "Relationship")
            .FirstOrDefault(relation => (string?)relation.Attribute("Id") == identifiantRelation)
            ?.Attribute("Target")?.Value;

        if (string.IsNullOrEmpty(cible))
            return "xl/worksheets/sheet1.xml";

        return cible.StartsWith('/') ? cible.TrimStart('/') : $"xl/{cible}";
    }

    private static IReadOnlyList<string> LireTextesPartages(ZipArchive archive)
    {
        var textesPartages = ChargerXml(archive, "xl/sharedStrings.xml");
        if (textesPartages is null)
            return Array.Empty<string>();

        return textesPartages.Root!.Elements(EspaceTableur + "si")
            .Select(texte => string.Concat(texte.Descendants(EspaceTableur + "t").Select(morceau => morceau.Value)))
            .ToList();
    }

    private static List<IReadOnlyList<string>> LireLignes(XDocument feuille, IReadOnlyList<string> textesPartages)
    {
        var lignes = new List<IReadOnlyList<string>>();

        foreach (var ligneXml in feuille.Descendants(EspaceTableur + "row"))
        {
            var numeroLigne = (int?)ligneXml.Attribute("r") ?? lignes.Count + 1;
            if (numeroLigne > NombreMaximumDeLignesLues)
                throw new ErreurDeLectureExpliquee($"Ce fichier dépasse {NombreMaximumDeLignesLues} lignes.");

            while (lignes.Count < numeroLigne - 1)
                lignes.Add(Array.Empty<string>());

            var cellules = new List<string>();
            var indexColonneSuivante = 0;
            foreach (var celluleXml in ligneXml.Elements(EspaceTableur + "c"))
            {
                var reference = (string?)celluleXml.Attribute("r");
                var indexColonne = reference is null ? indexColonneSuivante : IndexDeColonne(reference);
                indexColonneSuivante = indexColonne + 1;
                if (indexColonne >= NombreMaximumDeColonnesLues)
                    continue;

                while (cellules.Count < indexColonne)
                    cellules.Add(string.Empty);
                cellules.Add(LireValeur(celluleXml, textesPartages));
            }

            lignes.Add(cellules);
        }

        return lignes;
    }

    private static string LireValeur(XElement cellule, IReadOnlyList<string> textesPartages)
    {
        var typeDeCellule = (string?)cellule.Attribute("t");
        var valeur = cellule.Element(EspaceTableur + "v")?.Value;

        return typeDeCellule switch
        {
            "s" when int.TryParse(valeur, out var indexTextePartage) && indexTextePartage >= 0 && indexTextePartage < textesPartages.Count
                => textesPartages[indexTextePartage],
            "s" => string.Empty,
            "inlineStr" => string.Concat(cellule.Descendants(EspaceTableur + "t").Select(morceau => morceau.Value)),
            "b" => valeur == "1" ? "VRAI" : "FAUX",
            "e" => string.Empty,
            _ => valeur ?? string.Empty
        };
    }

    /// <summary>"A1" donne 0, "L7" donne 11, "AA3" donne 26.</summary>
    public static int IndexDeColonne(string referenceDeCellule)
    {
        var index = 0;
        foreach (var caractere in referenceDeCellule.TakeWhile(char.IsLetter))
            index = index * 26 + (char.ToUpperInvariant(caractere) - 'A' + 1);
        return Math.Max(index - 1, 0);
    }

    private static XDocument? ChargerXml(ZipArchive archive, string chemin)
    {
        var entree = archive.GetEntry(chemin);
        if (entree is null)
            return null;

        if (entree.Length > TailleMaximaleDecompresseeParPartie)
            throw new ErreurDeLectureExpliquee("Ce fichier est trop volumineux une fois décompressé.");

        var reglagesDeLecture = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = TailleMaximaleDecompresseeParPartie
        };

        using var flux = entree.Open();
        using var lecteurXml = XmlReader.Create(flux, reglagesDeLecture);
        return XDocument.Load(lecteurXml);
    }
}
