using HECI_Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HECI_Gestion.Infrastructure.Persistence;

/// <summary>
/// Le schéma est créé par les scripts SQL (dossier Migrations), seule source de vérité.
/// La configuration EF ne fait que décrire ce schéma (noms, clés, relations).
/// </summary>
public class HeciDbContext : DbContext
{
    public HeciDbContext(DbContextOptions<HeciDbContext> options) : base(options)
    {
    }

    public DbSet<AnneeScolaire> AnneesScolaires => Set<AnneeScolaire>();
    public DbSet<Pantheon> Pantheons => Set<Pantheon>();
    public DbSet<Filiere> Filieres => Set<Filiere>();
    public DbSet<Niveau> Niveaux => Set<Niveau>();
    public DbSet<Semestre> Semestres => Set<Semestre>();
    public DbSet<HistoriqueAction> HistoriqueActions => Set<HistoriqueAction>();
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<TarifScolarite> TarifsScolarite => Set<TarifScolarite>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<MatiereOfferte> MatieresOffertes => Set<MatiereOfferte>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HeciDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
