using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Domain.Entities;

public class Utilisateur : BaseEntity
{
    public string NomUtilisateur { get; private set; } = string.Empty;
    public string MotDePasseHash { get; private set; } = string.Empty;
    public string NomComplet { get; private set; } = string.Empty;
    public RoleUtilisateur Role { get; private set; } = RoleUtilisateur.Secretaire;
    public bool EstActif { get; private set; } = true;
    public DateTime? DerniereConnexion { get; private set; }

    public bool DoitChangerMotDePasse { get; private set; }
    public int NombreEchecsConnexion { get; private set; }
    public DateTime? VerrouilleJusqua { get; private set; }

    private Utilisateur() { }

    public static Utilisateur Creer(
        string nomUtilisateur,
        string motDePasseHash,
        string nomComplet,
        RoleUtilisateur role = RoleUtilisateur.Secretaire,
        bool doitChangerMotDePasse = false)
    {
        if (string.IsNullOrWhiteSpace(nomUtilisateur))
            throw new ArgumentException("Le nom d'utilisateur est obligatoire.");
        if (nomUtilisateur.Trim().Length > 50)
            throw new ArgumentException("Le nom d'utilisateur ne doit pas dépasser 50 caractères.");
        if (string.IsNullOrWhiteSpace(nomComplet))
            throw new ArgumentException("Le nom complet est obligatoire.");
        if (string.IsNullOrWhiteSpace(motDePasseHash))
            throw new ArgumentException("Le mot de passe est obligatoire.");

        return new Utilisateur
        {
            NomUtilisateur = NormaliserNomUtilisateur(nomUtilisateur),
            MotDePasseHash = motDePasseHash,
            NomComplet = nomComplet.Trim(),
            Role = role,
            EstActif = true,
            DoitChangerMotDePasse = doitChangerMotDePasse
        };
    }

    public static string NormaliserNomUtilisateur(string nomUtilisateur)
        => (nomUtilisateur ?? string.Empty).Trim().ToLowerInvariant();

    public bool EstVerrouilleA(DateTime utcNow)
        => VerrouilleJusqua.HasValue && VerrouilleJusqua.Value > utcNow;

    public void EnregistrerConnexionReussie(DateTime utcNow)
    {
        DerniereConnexion = utcNow;
        NombreEchecsConnexion = 0;
        VerrouilleJusqua = null;
    }

    public void EnregistrerEchecConnexion(DateTime utcNow, int nombreMaximumEchecs, TimeSpan dureeVerrouillage)
    {
        NombreEchecsConnexion++;

        if (NombreEchecsConnexion >= nombreMaximumEchecs)
        {
            VerrouilleJusqua = utcNow.Add(dureeVerrouillage);
            NombreEchecsConnexion = 0;
        }
    }

    public void ChangerMotDePasse(string nouveauMotDePasseHash)
    {
        if (string.IsNullOrWhiteSpace(nouveauMotDePasseHash))
            throw new ArgumentException("Le mot de passe est obligatoire.");

        MotDePasseHash = nouveauMotDePasseHash;
        DoitChangerMotDePasse = false;
    }

    public void RemplacerHashSansChangerMotDePasse(string nouveauMotDePasseHash)
    {
        if (string.IsNullOrWhiteSpace(nouveauMotDePasseHash))
            throw new ArgumentException("Le hash est obligatoire.");

        MotDePasseHash = nouveauMotDePasseHash;
    }

    public void Desactiver() => EstActif = false;
    public void Reactiver() => EstActif = true;
}
