using HECI_Gestion.Application.Common;
using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Abstractions;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Services;

namespace HECI_Gestion.Application.Notes;

public sealed class NoteService : INoteService
{
    private readonly INoteRepository _repository;
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly ISemestreRepository _semestreRepository;
    private readonly IMatiereOfferteRepository _matiereOfferteRepository;
    private readonly IAuditService _auditService;
    private readonly IClock _clock;
    private readonly ICurrentUser _currentUser;

    public NoteService(
        INoteRepository repository,
        IInscriptionRepository inscriptionRepository,
        ISemestreRepository semestreRepository,
        IMatiereOfferteRepository matiereOfferteRepository,
        IAuditService auditService,
        IClock clock,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _inscriptionRepository = inscriptionRepository;
        _semestreRepository = semestreRepository;
        _matiereOfferteRepository = matiereOfferteRepository;
        _auditService = auditService;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Result<Note>> SaisirOuModifierAsync(
        Guid inscriptionId, Guid matiereOfferteId, Guid semestreId,
        int? noteSur20Centiemes, bool estAbsent = false, string? appreciation = null,
        CancellationToken cancellationToken = default)
    {
        var contexte = await ChargerContexteDeSaisieAsync(inscriptionId, semestreId, cancellationToken);
        if (contexte.IsFailure)
            return Result.Failure<Note>(contexte.Error);

        if (contexte.Value.EstVerrouille)
            return Result.Failure<Note>(Error.Conflict(contexte.Value.MessageVerrouillage!));

        if (contexte.Value.MatieresOffertes.All(matiere => matiere.Id != matiereOfferteId))
            return Result.Failure<Note>(Error.Validation("Cette matière n'est pas offerte à la classe de l'étudiant."));

        var existante = await _repository.GetAsync(inscriptionId, matiereOfferteId, semestreId, cancellationToken);

        try
        {
            if (existante is null)
            {
                var note = Note.Creer(inscriptionId, matiereOfferteId, semestreId, noteSur20Centiemes, estAbsent, appreciation);
                note.MarkAsCreated(_currentUser.UserId, _clock.UtcNow);
                await _repository.AddAsync(note, cancellationToken);

                await _auditService.EnregistrerAsync("Note.Saisir", "Note", note.Id.ToString(),
                    nouvellesValeurs: new { noteSur20Centiemes, estAbsent },
                    cancellationToken: cancellationToken);
                return Result.Success(note);
            }

            var anciennesValeurs = new { existante.NoteSur20, existante.EstAbsent };
            existante.ModifierNote(noteSur20Centiemes, estAbsent, appreciation);
            existante.MarkAsUpdated(_currentUser.UserId, _clock.UtcNow);
            await _repository.UpdateAsync(existante, cancellationToken);

            await _auditService.EnregistrerAsync("Note.Modifier", "Note", existante.Id.ToString(),
                anciennesValeurs: anciennesValeurs,
                nouvellesValeurs: new { noteSur20Centiemes, estAbsent },
                cancellationToken: cancellationToken);
            return Result.Success(existante);
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<Note>(ErreursDomaine.VersErreur(exception));
        }
    }

    public async Task<Result<FeuilleDeNotes>> GetFeuilleDeNotesAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default)
    {
        var contexte = await ChargerContexteDeSaisieAsync(inscriptionId, semestreId, cancellationToken);
        if (contexte.IsFailure)
            return Result.Failure<FeuilleDeNotes>(contexte.Error);

        var notesExistantes = await _repository.GetByInscriptionAndSemestreAsync(inscriptionId, semestreId, cancellationToken);
        var notesParMatiereOfferte = notesExistantes.ToDictionary(note => note.MatiereOfferteId);

        var lignes = contexte.Value.MatieresOffertes
            .OrderBy(matiereOfferte => matiereOfferte.Matiere?.Libelle)
            .Select(matiereOfferte =>
            {
                notesParMatiereOfferte.TryGetValue(matiereOfferte.Id, out var note);
                return new LigneFeuilleDeNotes(
                    matiereOfferte.Id,
                    matiereOfferte.Matiere?.Libelle ?? "—",
                    matiereOfferte.Coefficient,
                    note?.NoteSur20,
                    note?.EstAbsent ?? false,
                    note?.Appreciation);
            })
            .ToList();

        var moyenne = CalculateurMoyenne.Calculer(lignes.Select(ligne =>
            new NotePonderee(ligne.NoteSur20EnCentiemes, ligne.EstAbsent, ligne.CoefficientEnCentiemes)));

        return Result.Success(new FeuilleDeNotes(lignes, moyenne, contexte.Value.EstVerrouille));
    }

    public async Task<Result<int>> EnregistrerFeuilleDeNotesAsync(
        Guid inscriptionId, Guid semestreId, IReadOnlyList<SaisieNote> saisies, CancellationToken cancellationToken = default)
    {
        var contexte = await ChargerContexteDeSaisieAsync(inscriptionId, semestreId, cancellationToken);
        if (contexte.IsFailure)
            return Result.Failure<int>(contexte.Error);

        if (contexte.Value.EstVerrouille)
            return Result.Failure<int>(Error.Conflict(contexte.Value.MessageVerrouillage!));

        var identifiantsMatieresOffertes = contexte.Value.MatieresOffertes.Select(matiere => matiere.Id).ToHashSet();
        var notesExistantes = (await _repository.GetByInscriptionAndSemestreAsync(inscriptionId, semestreId, cancellationToken))
            .ToDictionary(note => note.MatiereOfferteId);

        var notesAAjouter = new List<Note>();
        var notesAModifier = new List<Note>();
        var maintenant = _clock.UtcNow;

        try
        {
            foreach (var saisie in saisies)
            {
                if (!identifiantsMatieresOffertes.Contains(saisie.MatiereOfferteId))
                    return Result.Failure<int>(Error.Validation("Une des matières n'est pas offerte à la classe de l'étudiant."));

                var saisieVide = saisie.NoteSur20EnCentiemes is null && !saisie.EstAbsent && string.IsNullOrWhiteSpace(saisie.Appreciation);

                if (notesExistantes.TryGetValue(saisie.MatiereOfferteId, out var noteExistante))
                {
                    if (noteExistante.EstIdentiqueA(saisie.NoteSur20EnCentiemes, saisie.EstAbsent, saisie.Appreciation))
                        continue;

                    noteExistante.ModifierNote(saisie.NoteSur20EnCentiemes, saisie.EstAbsent, saisie.Appreciation);
                    noteExistante.MarkAsUpdated(_currentUser.UserId, maintenant);
                    notesAModifier.Add(noteExistante);
                }
                else if (!saisieVide)
                {
                    var nouvelleNote = Note.Creer(inscriptionId, saisie.MatiereOfferteId, semestreId,
                        saisie.NoteSur20EnCentiemes, saisie.EstAbsent, saisie.Appreciation);
                    nouvelleNote.MarkAsCreated(_currentUser.UserId, maintenant);
                    notesAAjouter.Add(nouvelleNote);
                }
            }
        }
        catch (Exception exception) when (ErreursDomaine.EstUneRegleNonRespectee(exception))
        {
            return Result.Failure<int>(ErreursDomaine.VersErreur(exception));
        }

        var nombreDeNotesEnregistrees = notesAAjouter.Count + notesAModifier.Count;
        if (nombreDeNotesEnregistrees == 0)
            return Result.Success(0);

        await _repository.EnregistrerLotAsync(notesAAjouter, notesAModifier, cancellationToken);

        await _auditService.EnregistrerAsync(
            "Note.EnregistrerFeuille", "Inscription", inscriptionId.ToString(),
            nouvellesValeurs: new { semestreId, NotesAjoutees = notesAAjouter.Count, NotesModifiees = notesAModifier.Count },
            cancellationToken: cancellationToken);

        return Result.Success(nombreDeNotesEnregistrees);
    }

    public Task<IReadOnlyList<Note>> GetByInscriptionAndSemestreAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default)
        => _repository.GetByInscriptionAndSemestreAsync(inscriptionId, semestreId, cancellationToken);

    public async Task<decimal?> CalculerMoyenneAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default)
    {
        var notes = await _repository.GetByInscriptionAndSemestreAsync(inscriptionId, semestreId, cancellationToken);

        return CalculateurMoyenne.Calculer(notes
            .Where(note => note.MatiereOfferte is not null)
            .Select(note => new NotePonderee(note.NoteSur20, note.EstAbsent, note.MatiereOfferte!.Coefficient)));
    }

    private sealed record ContexteDeSaisie(
        Inscription Inscription,
        Semestre Semestre,
        IReadOnlyList<MatiereOfferte> MatieresOffertes,
        string? MessageVerrouillage)
    {
        public bool EstVerrouille => MessageVerrouillage is not null;
    }

    private async Task<Result<ContexteDeSaisie>> ChargerContexteDeSaisieAsync(
        Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken)
    {
        var inscription = await _inscriptionRepository.GetByIdAsync(inscriptionId, cancellationToken);
        if (inscription is null)
            return Result.Failure<ContexteDeSaisie>(Error.NotFound(MessagesErreur.InscriptionIntrouvable));

        var semestre = await _semestreRepository.GetByIdAsync(semestreId, cancellationToken);
        if (semestre is null)
            return Result.Failure<ContexteDeSaisie>(Error.NotFound("Semestre introuvable."));

        if (semestre.AnneeScolaireId != inscription.AnneeScolaireId)
            return Result.Failure<ContexteDeSaisie>(Error.Validation("Ce semestre n'appartient pas à l'année de l'inscription."));

        var matieresOffertes = await _matiereOfferteRepository.GetByClasseAsync(
            inscription.AnneeScolaireId, inscription.FiliereId, inscription.NiveauId, cancellationToken);

        string? messageVerrouillage = null;
        if (inscription.EstAnnulee)
            messageVerrouillage = MessagesErreur.InscriptionAnnulee;
        else if (inscription.AnneeScolaire is { EstModifiable: false })
            messageVerrouillage = MessagesErreur.AnneeVerrouillee;
        else if (semestre.EstVerrouille)
            messageVerrouillage = MessagesErreur.SemestreVerrouille;

        return Result.Success(new ContexteDeSaisie(inscription, semestre, matieresOffertes, messageVerrouillage));
    }
}
