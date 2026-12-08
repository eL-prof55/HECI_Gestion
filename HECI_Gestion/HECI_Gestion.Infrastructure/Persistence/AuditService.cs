using HECI_Gestion.Application.Common;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HECI_Gestion.Infrastructure.Persistence;

public sealed class AuditService : IAuditService
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AuditService(
        IDbContextFactory<HeciDbContext> dbContextFactory,
        ICurrentUser currentUser,
        IClock clock)
    {
        _dbContextFactory = dbContextFactory;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task EnregistrerAsync(
        string action,
        string entite,
        string? entiteId = null,
        object? anciennesValeurs = null,
        object? nouvellesValeurs = null,
        string? motif = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var historique = HistoriqueAction.Creer(
            utilisateurId: _currentUser.UserId,
            nomUtilisateur: _currentUser.UserName,
            action: action,
            entite: entite,
            entiteId: entiteId,
            anciennesValeurs: Serialize(anciennesValeurs),
            nouvellesValeurs: Serialize(nouvellesValeurs),
            utcNow: _clock.UtcNow,
            ordinateur: Environment.MachineName,
            motif: motif);

        context.HistoriqueActions.Add(historique);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static string? Serialize(object? value)
    {
        if (value is null) return null;
        return JsonSerializer.Serialize(value, JsonOptions);
    }
}
