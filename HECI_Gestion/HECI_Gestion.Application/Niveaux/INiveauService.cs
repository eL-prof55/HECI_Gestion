using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Application.Niveaux;

public interface INiveauService
{
    Task<Result<Niveau>> CreerAsync(int ordre, string libelle, CancellationToken cancellationToken = default);
    Task<Result> ModifierAsync(Guid id, string libelle, CancellationToken cancellationToken = default);
    Task<Result> DesactiverAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> ReactiverAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Niveau?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Niveau>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
}