using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Application.Common;

public interface IAuditService
{
    Task EnregistrerAsync(
        string action,
        string entite,
        string? entiteId = null,
        object? anciennesValeurs = null,
        object? nouvellesValeurs = null,
        string? motif = null,
        CancellationToken cancellationToken = default );
}