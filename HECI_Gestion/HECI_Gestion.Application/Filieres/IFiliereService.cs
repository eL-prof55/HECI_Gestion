using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Application.Filieres;

public interface IFiliereService
{
    Task<Result<Filiere>> CreerAsync(Guid pantheonId, string code, string libelle, CancellationToken cancellationToken = default);
    Task<Result> ModifierAsync(Guid id, string code, string libelle, CancellationToken cancellationToken = default);
    Task<Result> DesactiverAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> ReactiverAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Filiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Filiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Filiere>> GetByPantheonAsync(Guid pantheonId, CancellationToken cancellationToken = default);
}