using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence.Repositories;

public sealed class NoteRepository : INoteRepository
{
    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;

    public NoteRepository(IDbContextFactory<HeciDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(note => note.Id == id && !note.IsDeleted, cancellationToken);
    }

    public async Task<Note?> GetAsync(Guid inscriptionId, Guid matiereOfferteId, Guid semestreId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(note =>
                note.InscriptionId == inscriptionId &&
                note.MatiereOfferteId == matiereOfferteId &&
                note.SemestreId == semestreId &&
                !note.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Note>> GetByInscriptionAndSemestreAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Notes
            .AsNoTracking()
            .Include(note => note.MatiereOfferte)
                .ThenInclude(matiereOfferte => matiereOfferte!.Matiere)
            .Where(note => note.InscriptionId == inscriptionId && note.SemestreId == semestreId && !note.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Note note, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.Notes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Note note, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        await MiseAJourEntite.MettreAJourAsync(context, note, cancellationToken);
    }

    public async Task EnregistrerLotAsync(IReadOnlyCollection<Note> notesAAjouter, IReadOnlyCollection<Note> notesAModifier, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.Notes.AddRange(notesAAjouter);

        foreach (var noteModifiee in notesAModifier)
            await MiseAJourEntite.CopierValeursDansEntiteSuivieAsync(context, noteModifiee, cancellationToken);

        // Un seul SaveChanges = une seule transaction pour tout le lot
        await context.SaveChangesAsync(cancellationToken);
    }
}
