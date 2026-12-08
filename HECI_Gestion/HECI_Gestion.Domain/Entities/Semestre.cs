using System;
using System.Collections.Generic;
using System.Text;

namespace HECI_Gestion.Domain.Entities;

public class Semestre : BaseEntity
{
    public Guid AnneeScolaireId { get; private set; }
    public int Numero { get; private set; }              // 1 ou 2
    public string Libelle { get; private set; } = string.Empty;
    public DateTime? DateDebut { get; private set; }
    public DateTime? DateFin { get; private set; }
    public bool EstVerrouille { get; private set; }

    public AnneeScolaire? AnneeScolaire { get; private set; }

    private Semestre() { }

    public static Semestre Creer(Guid anneeScolaireId, int numero, string libelle)
    {
        if (numero is < 1 or > 2)
            throw new ArgumentOutOfRangeException(nameof(numero), "Le numéro de semestre doit être 1 ou 2.");

        return new Semestre
        {
            AnneeScolaireId = anneeScolaireId,
            Numero = numero,
            Libelle = libelle.Trim(),
            EstVerrouille = false
        };
    }

    public void Verrouiller() => EstVerrouille = true;
    public void Deverrouiller() => EstVerrouille = false;
}