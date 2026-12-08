using HECI_Gestion.Application.Common.Repositories;
using HECI_Gestion.Domain.Entities;
using HECI_Gestion.Domain.Enums;

namespace HECI_Gestion.Application.Tests.Doublures;

/// <summary>Dépôts en mémoire, juste assez complets pour tester les règles des services.</summary>
public sealed class DepotAnneesEnMemoire : IAnneeScolaireRepository
{
    public List<AnneeScolaire> Annees { get; } = new();
    public List<Semestre> Semestres { get; } = new();

    public Task<AnneeScolaire?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Annees.FirstOrDefault(annee => annee.Id == id));

    public Task<AnneeScolaire?> GetActiveAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Annees.FirstOrDefault(annee => annee.Statut == StatutAnneeScolaire.Active));

    public Task<IReadOnlyList<AnneeScolaire>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<AnneeScolaire>>(Annees.ToList());

    public Task<bool> ExistsByLibelleAsync(string libelle, CancellationToken cancellationToken = default)
        => Task.FromResult(Annees.Any(annee => annee.Libelle == libelle.Trim()));

    public Task AjouterAvecSemestresAsync(AnneeScolaire annee, IReadOnlyList<Semestre> semestres, CancellationToken cancellationToken = default)
    {
        Annees.Add(annee);
        Semestres.AddRange(semestres);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(AnneeScolaire annee, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task RemplacerAnneeActiveAsync(AnneeScolaire? ancienneAnneeActive, AnneeScolaire nouvelleAnneeActive, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

public sealed class DepotEtudiantsEnMemoire : IEtudiantRepository
{
    public List<Etudiant> Etudiants { get; } = new();

    public Task<Etudiant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Etudiants.FirstOrDefault(etudiant => etudiant.Id == id));

    public Task<Etudiant?> GetByMatriculeAsync(string matricule, CancellationToken cancellationToken = default)
        => Task.FromResult(Etudiants.FirstOrDefault(etudiant => etudiant.Matricule == matricule.Trim().ToUpperInvariant()));

    public Task<IReadOnlyList<Etudiant>> SearchAsync(string? termeNormalise, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Etudiant>>(EtudiantsCorrespondant(termeNormalise)
            .OrderBy(etudiant => etudiant.Nom).ThenBy(etudiant => etudiant.Prenoms)
            .Skip(skip).Take(take).ToList());

    public Task<int> CompterAsync(string? termeNormalise, CancellationToken cancellationToken = default)
        => Task.FromResult(EtudiantsCorrespondant(termeNormalise).Count());

    private IEnumerable<Etudiant> EtudiantsCorrespondant(string? termeNormalise)
        => Etudiants.Where(etudiant => termeNormalise is null || etudiant.NomNormalise.Contains(termeNormalise) || etudiant.PrenomsNormalise.Contains(termeNormalise));

    public Task<bool> ExistsMatriculeAsync(string matricule, CancellationToken cancellationToken = default)
        => Task.FromResult(Etudiants.Any(etudiant => etudiant.Matricule == matricule.Trim().ToUpperInvariant()));

    public Task AddAsync(Etudiant etudiant, CancellationToken cancellationToken = default)
    {
        Etudiants.Add(etudiant);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Etudiant etudiant, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public sealed class DepotFilieresEnMemoire : IFiliereRepository
{
    public List<Filiere> Filieres { get; } = new();

    public Task<Filiere?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Filieres.FirstOrDefault(filiere => filiere.Id == id));

    public Task<IReadOnlyList<Filiere>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Filiere>>(Filieres.Where(filiere => !actifsUniquement || filiere.EstActive).ToList());

    public Task<IReadOnlyList<Filiere>> GetByPantheonAsync(Guid pantheonId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Filiere>>(Filieres.Where(filiere => filiere.PantheonId == pantheonId).ToList());

    public Task<bool> ExistsAsync(Guid pantheonId, string code, Guid? filiereIdAExclure = null, CancellationToken cancellationToken = default)
        => Task.FromResult(Filieres.Any(filiere => filiere.PantheonId == pantheonId
                                                   && filiere.Code == code.Trim().ToUpperInvariant()
                                                   && filiere.Id != filiereIdAExclure));

    public Task AddAsync(Filiere filiere, CancellationToken cancellationToken = default)
    {
        Filieres.Add(filiere);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Filiere filiere, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public sealed class DepotNiveauxEnMemoire : INiveauRepository
{
    public List<Niveau> Niveaux { get; } = new();

    public Task<Niveau?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Niveaux.FirstOrDefault(niveau => niveau.Id == id));

    public Task<IReadOnlyList<Niveau>> GetAllAsync(bool actifsUniquement = true, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Niveau>>(Niveaux.Where(niveau => !actifsUniquement || niveau.EstActif).ToList());

    public Task<bool> ExistsByOrdreAsync(int ordre, CancellationToken cancellationToken = default)
        => Task.FromResult(Niveaux.Any(niveau => niveau.Ordre == ordre));

    public Task AddAsync(Niveau niveau, CancellationToken cancellationToken = default)
    {
        Niveaux.Add(niveau);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Niveau niveau, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public sealed class DepotInscriptionsEnMemoire : IInscriptionRepository
{
    // Les entités liées (Include) ne sont pas simulées : le verrouillage d'année
    // est testé en intégration dans HECI_Gestion.Infrastructure.Tests.
    public List<Inscription> Inscriptions { get; } = new();

    public Task<Inscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Inscriptions.FirstOrDefault(inscription => inscription.Id == id));

    public Task<Inscription?> GetNonAnnuleeByEtudiantAndAnneeAsync(Guid etudiantId, Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => Task.FromResult(Inscriptions.FirstOrDefault(inscription => inscription.EtudiantId == etudiantId
                                                                      && inscription.AnneeScolaireId == anneeScolaireId
                                                                      && inscription.Statut != StatutInscription.Annulee));

    public Task<IReadOnlyList<Inscription>> GetByEtudiantAsync(Guid etudiantId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Inscription>>(Inscriptions.Where(inscription => inscription.EtudiantId == etudiantId).ToList());

    public Task<IReadOnlyList<Inscription>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Inscription>>(Inscriptions.Where(inscription => inscription.AnneeScolaireId == anneeScolaireId).ToList());

    public Task<IReadOnlyList<Inscription>> GetRecentesAsync(int nombreMaximum, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Inscription>>(Inscriptions.Take(nombreMaximum).ToList());

    public Task AddAsync(Inscription inscription, CancellationToken cancellationToken = default)
    {
        Inscriptions.Add(inscription);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Inscription inscription, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public sealed class DepotPaiementsEnMemoire : IPaiementRepository
{
    public List<Paiement> Paiements { get; } = new();

    public Task<Paiement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Paiements.FirstOrDefault(paiement => paiement.Id == id));

    public Task<IReadOnlyList<Paiement>> GetByInscriptionAsync(Guid inscriptionId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Paiement>>(Paiements.Where(paiement => paiement.InscriptionId == inscriptionId).ToList());

    public Task<IReadOnlyList<Paiement>> GetRecentsAsync(int nombreMaximum, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Paiement>>(Paiements.Take(nombreMaximum).ToList());

    public Task<IReadOnlyDictionary<Guid, int>> GetTotauxValidesParInscriptionAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyDictionary<Guid, int>>(Paiements
            .Where(paiement => paiement.EstValide)
            .GroupBy(paiement => paiement.InscriptionId)
            .ToDictionary(groupe => groupe.Key, groupe => groupe.Sum(paiement => paiement.Montant)));

    public Task AddAsync(Paiement paiement, CancellationToken cancellationToken = default)
    {
        Paiements.Add(paiement);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Paiement paiement, CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public sealed class DepotTarifsEnMemoire : ITarifRepository
{
    public List<TarifScolarite> Tarifs { get; } = new();

    public Task<TarifScolarite?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Tarifs.FirstOrDefault(tarif => tarif.Id == id));

    public Task<IReadOnlyList<TarifScolarite>> GetByAnneeAsync(Guid anneeScolaireId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<TarifScolarite>>(Tarifs.Where(tarif => tarif.AnneeScolaireId == anneeScolaireId).ToList());

    public Task<IReadOnlyList<TarifScolarite>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<TarifScolarite>>(Tarifs.ToList());

    public Task<TarifScolarite?> GetTarifAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId = null, Guid? pantheonId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(HECI_Gestion.Application.Finances.SelectionTarif.Trouver(
            Tarifs.Where(tarif => tarif.AnneeScolaireId == anneeScolaireId), niveauId, filiereId, pantheonId));

    public Task<bool> ExistsAsync(Guid anneeScolaireId, Guid niveauId, Guid? filiereId, Guid? pantheonId, CancellationToken cancellationToken = default)
        => Task.FromResult(Tarifs.Any(tarif => tarif.AnneeScolaireId == anneeScolaireId && tarif.NiveauId == niveauId
                                               && tarif.FiliereId == filiereId && tarif.PantheonId == pantheonId));

    public Task AddAsync(TarifScolarite tarif, CancellationToken cancellationToken = default)
    {
        Tarifs.Add(tarif);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TarifScolarite tarif, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
