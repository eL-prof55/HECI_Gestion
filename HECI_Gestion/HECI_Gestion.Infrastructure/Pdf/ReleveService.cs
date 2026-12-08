using System.Globalization;
using HECI_Gestion.Application.Notes;
using HECI_Gestion.Domain.Common;
using HECI_Gestion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HECI_Gestion.Infrastructure.Pdf;

public sealed class ReleveService : IReleveService
{
    private static readonly CultureInfo CultureFrancaise = CultureInfo.GetCultureInfo("fr-FR");

    // Couleurs relevées sur le logo HECI
    private const string BleuHeci = "#022871";
    private const string OrangeHeci = "#F78802";

    private readonly IDbContextFactory<HeciDbContext> _dbContextFactory;
    private readonly INoteService _noteService;
    private readonly IClock _clock;

    static ReleveService()
    {
        // Licence Community : vérifier l'éligibilité de l'établissement (voir l'audit, point X3).
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public ReleveService(IDbContextFactory<HeciDbContext> dbContextFactory, INoteService noteService, IClock clock)
    {
        _dbContextFactory = dbContextFactory;
        _noteService = noteService;
        _clock = clock;
    }

    public async Task<byte[]> GenererReleveAsync(Guid inscriptionId, Guid semestreId, CancellationToken cancellationToken = default)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var inscription = await context.Inscriptions
            .AsNoTracking()
            .Include(i => i.Etudiant)
            .Include(i => i.Filiere)
            .Include(i => i.Niveau)
            .Include(i => i.AnneeScolaire)
            .FirstOrDefaultAsync(i => i.Id == inscriptionId && !i.IsDeleted, cancellationToken)
            ?? throw new InvalidOperationException("Inscription introuvable.");

        var semestre = await context.Semestres
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == semestreId && !s.IsDeleted, cancellationToken)
            ?? throw new InvalidOperationException("Semestre introuvable.");

        if (semestre.AnneeScolaireId != inscription.AnneeScolaireId)
            throw new InvalidOperationException("Ce semestre n'appartient pas à l'année de l'inscription.");

        var feuille = await _noteService.GetFeuilleDeNotesAsync(inscriptionId, semestreId, cancellationToken);
        if (feuille.IsFailure)
            throw new InvalidOperationException(feuille.Error.Message);

        var lignes = feuille.Value.Lignes;
        var moyenne = feuille.Value.Moyenne;
        var dateGeneration = _clock.UtcNow.ToLocalTime();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(style => style.FontSize(11));

                page.Header().Column(colonne =>
                {
                    // Le logo contient déjà le nom de l'école et les villes
                    colonne.Item().AlignCenter().Width(190).Image(LogoEtablissement.ContenuPng);
                    colonne.Item().PaddingTop(10).AlignCenter()
                        .Text("RELEVÉ DE NOTES").Bold().FontSize(15).FontColor(BleuHeci);
                    colonne.Item().PaddingTop(6).LineHorizontal(2).LineColor(OrangeHeci);
                });

                page.Content().PaddingTop(20).Column(colonne =>
                {
                    colonne.Item().Text($"Étudiant : {inscription.Etudiant?.Nom} {inscription.Etudiant?.Prenoms}").Bold();
                    colonne.Item().Text($"Matricule : {inscription.Etudiant?.Matricule}");
                    colonne.Item().Text($"Filière : {inscription.Filiere?.Libelle}");
                    colonne.Item().Text($"Niveau : {inscription.Niveau?.Libelle}");
                    colonne.Item().Text($"Année scolaire : {inscription.AnneeScolaire?.Libelle}");
                    colonne.Item().Text($"Semestre : {semestre.Libelle}");
                    colonne.Item().PaddingTop(15);

                    colonne.Item().Table(table =>
                    {
                        table.ColumnsDefinition(colonnes =>
                        {
                            colonnes.RelativeColumn(3);
                            colonnes.RelativeColumn(1);
                            colonnes.RelativeColumn(1);
                            colonnes.RelativeColumn(2);
                        });

                        table.Header(entete =>
                        {
                            entete.Cell().Background(BleuHeci).Padding(5).Text("Matière").Bold().FontColor(Colors.White);
                            entete.Cell().Background(BleuHeci).Padding(5).Text("Coef.").Bold().FontColor(Colors.White);
                            entete.Cell().Background(BleuHeci).Padding(5).Text("Note").Bold().FontColor(Colors.White);
                            entete.Cell().Background(BleuHeci).Padding(5).Text("Appréciation").Bold().FontColor(Colors.White);
                        });

                        foreach (var ligne in lignes)
                        {
                            var noteAffichee = ligne.EstAbsent
                                ? "ABS"
                                : ligne.NoteSur20EnCentiemes.HasValue
                                    ? (ligne.NoteSur20EnCentiemes.Value / 100m).ToString("0.00", CultureFrancaise)
                                    : "—";

                            table.Cell().BorderBottom(0.5f).Padding(5).Text(ligne.MatiereLibelle);
                            table.Cell().BorderBottom(0.5f).Padding(5).Text((ligne.CoefficientEnCentiemes / 100m).ToString("0.##", CultureFrancaise));
                            table.Cell().BorderBottom(0.5f).Padding(5).Text(noteAffichee);
                            table.Cell().BorderBottom(0.5f).Padding(5).Text(ligne.Appreciation ?? string.Empty);
                        }
                    });

                    var texteMoyenne = moyenne.HasValue
                        ? moyenne.Value.ToString("0.00", CultureFrancaise) + " / 20"
                        : "—";
                    colonne.Item().PaddingTop(20).Text($"Moyenne du semestre : {texteMoyenne}").Bold().FontSize(13);
                });

                page.Footer().AlignCenter().Text(texte =>
                {
                    texte.Span("Document généré le ");
                    texte.Span(dateGeneration.ToString("dd/MM/yyyy HH:mm", CultureFrancaise));
                });
            });
        });

        return document.GeneratePdf();
    }
}
