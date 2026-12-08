using HECI_Gestion.Domain.Common;

namespace HECI_Gestion.Application.Common;

/// <summary>
/// Le domaine signale une règle non respectée par une exception.
/// Les services la convertissent en Result pour que l'interface affiche un message au lieu de planter.
/// </summary>
public static class ErreursDomaine
{
    public static bool EstUneRegleNonRespectee(Exception exception)
        => exception is ArgumentException or InvalidOperationException;

    public static Error VersErreur(Exception exception)
    {
        var message = exception.Message;

        if (exception is ArgumentException argumentException && argumentException.ParamName is not null)
            message = message.Replace($" (Parameter '{argumentException.ParamName}')", string.Empty);

        return Error.Validation(message);
    }
}
