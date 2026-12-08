using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;

namespace HECI_Gestion.Application.MatieresOffertes;

public sealed class MatiereOfferteService : IMatiereOfferteService
{
    private readonly IMatiereOfferteRepository _repository;
    private readonly IAnneeScolaireRepository _anneeScolaireRepository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public MatiereOfferteService(
        IMatiereOfferteRepository repository,
        IAnneeScolaireRepository anneeScolaireRepository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _anneeScolaireRepository = anneeScolaireRepository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<MatiereOfferte>> CreerAsync(
        Guid anneeScolaireId, Guid filiereId, Guid niveauId, Guid matiereId,
        int coefficientEnCentiemes, int volumeHoraire = 0,
        CancellationToken cancellationToken = default)
    {
        var annee = await _anneeScolaireRepository.GetByIdAsync(anneeScolaireId, cancellationToken);
        if (annee is null)
            return Result.Failure<MatiereOfferte>(Error.NotFound("Année scolaire introuvable."));

        if (!annee.EstModifiable)
            return Result.Failure<MatiereOfferte>(Error.Conflict(MessagesErreur.AnneeVerrouillee));

        if (await _repository.ExistsAsync(anneeScolaireId, filiereId, niveauId, matiereId, cancellationToken))
            return Result.Failure<MatiereOfferte>(Error.Conflict("Cette matière est déjà offerte pour cette classe et cette année."));

        MatiereOfferte matiereOfferte;
        try
        {
            matiereOfferte = MatiereOfferte.Creer(anneeScolaireId, filiereId, niveauId, matiereId, coefficientEnCentiemes, volumeHoraire);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<MatiereOfferte>(ErreursDomaine.VersErreur(exception));
        }

        matiereOfferte.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(matiereOfferte, cancellationToken);

        await _auditService.EnregistrerAsync(
            "MatiereOfferte.Creer", "MatiereOfferte", matiereOfferte.Id.ToString(),
            nouvellesValeurs: new { anneeScolaireId, filiereId, niveauId, matiereId, coefficientEnCentiemes, volumeHoraire },
            cancellationToken: cancellationToken);

        return Result.Success(matiereOfferte);
    }

    public Task<IReadOnlyList<MatiereOfferte>> GetAllAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);
}
