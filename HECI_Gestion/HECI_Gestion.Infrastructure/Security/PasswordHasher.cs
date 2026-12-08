using System.Security.Cryptography;
using System.Text;
using HECI_Gestion.Application.Common;

namespace HECI_Gestion.Infrastructure.Security;

/// <summary>
/// Format stocké : "PBKDF2-SHA256$iterations$selBase64$hashBase64".
/// L'ancien format (SHA-256 hexadécimal sans sel, 64 caractères) est encore accepté
/// pour ne bloquer aucun compte existant ; il est remplacé à la connexion suivante.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const string Prefixe = "PBKDF2-SHA256";
    private const int NombreIterations = 210_000;
    private const int TailleSelEnOctets = 16;
    private const int TailleHashEnOctets = 32;

    public string Hacher(string motDePasse)
    {
        ArgumentNullException.ThrowIfNull(motDePasse);

        var sel = RandomNumberGenerator.GetBytes(TailleSelEnOctets);
        var hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, NombreIterations, HashAlgorithmName.SHA256, TailleHashEnOctets);

        return $"{Prefixe}${NombreIterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(hash)}";
    }

    public ResultatVerificationMotDePasse Verifier(string motDePasseHash, string motDePasseSaisi)
    {
        if (string.IsNullOrEmpty(motDePasseHash) || motDePasseSaisi is null)
            return ResultatVerificationMotDePasse.Echec;

        if (EstAncienFormatSha256(motDePasseHash))
        {
            var ancienHash = Convert.FromHexString(motDePasseHash);
            var hashSaisi = SHA256.HashData(Encoding.UTF8.GetBytes(motDePasseSaisi));
            return CryptographicOperations.FixedTimeEquals(ancienHash, hashSaisi)
                ? ResultatVerificationMotDePasse.SuccesAvecAncienFormat
                : ResultatVerificationMotDePasse.Echec;
        }

        var parties = motDePasseHash.Split('$');
        if (parties.Length != 4 || parties[0] != Prefixe || !int.TryParse(parties[1], out var iterations) || iterations <= 0)
            return ResultatVerificationMotDePasse.Echec;

        byte[] sel;
        byte[] hashAttendu;
        try
        {
            sel = Convert.FromBase64String(parties[2]);
            hashAttendu = Convert.FromBase64String(parties[3]);
        }
        catch (FormatException)
        {
            return ResultatVerificationMotDePasse.Echec;
        }

        var hashCalcule = Rfc2898DeriveBytes.Pbkdf2(motDePasseSaisi, sel, iterations, HashAlgorithmName.SHA256, hashAttendu.Length);

        if (!CryptographicOperations.FixedTimeEquals(hashAttendu, hashCalcule))
            return ResultatVerificationMotDePasse.Echec;

        return iterations < NombreIterations
            ? ResultatVerificationMotDePasse.SuccesAvecAncienFormat
            : ResultatVerificationMotDePasse.Succes;
    }

    private static bool EstAncienFormatSha256(string motDePasseHash)
        => motDePasseHash.Length == 64 && motDePasseHash.All(Uri.IsHexDigit);
}
