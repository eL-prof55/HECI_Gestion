namespace HECI_Gestion.Application.Etudiants.Import;

public sealed record EtudiantAImporter(
    string Matricule,
    string Nom,
    string Prenoms,
    string Sexe,
    DateTime? DateNaissance,
    string? LieuNaissance,
    string? Nationalite,
    string? Telephone1,
    string? Telephone2,
    string? Email,
    string? Adresse,
    string? Ville);

public sealed record LigneImportEtudiant(int NumeroLigneExcel, EtudiantAImporter Etudiant, string? Erreur)
{
    public bool EstValide => Erreur is null;
    public string Etat => EstValide ? "Prêt à importer" : Erreur!;
}

public sealed record ApercuImportEtudiants(IReadOnlyList<LigneImportEtudiant> Lignes)
{
    public IReadOnlyList<LigneImportEtudiant> LignesValides => Lignes.Where(ligne => ligne.EstValide).ToList();
    public int NombreLignesValides => Lignes.Count(ligne => ligne.EstValide);
    public int NombreLignesEnErreur => Lignes.Count(ligne => !ligne.EstValide);
}

public sealed record BilanImportEtudiants(int NombreEtudiantsImportes, IReadOnlyList<LigneImportEtudiant> LignesRefusees);
