using HECI_Gestion.Domain.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace HECI_Gestion.Presentation.Commun;

/// <summary>
/// Accès aux services depuis les vues. Les vues ne touchent jamais la base directement :
/// elles passent toujours par un service de la couche Application.
/// </summary>
public static class ServicesApplication
{
    public static TService Obtenir<TService>() where TService : notnull
        => ((App)System.Windows.Application.Current).Services.GetRequiredService<TService>();

    public static ICurrentUser UtilisateurConnecte => Obtenir<ICurrentUser>();
}
