namespace HECI_Gestion.Application.Common;

public enum ResultatVerificationMotDePasse
{
    Echec,
    Succes,
    SuccesAvecAncienFormat
}

public interface IPasswordHasher
{
    string Hacher(string motDePasse);
    ResultatVerificationMotDePasse Verifier(string motDePasseHash, string motDePasseSaisi);
}
