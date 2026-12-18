using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Entities;

public class ParcStationnement : BaseEntity, IAggregateRoot
{
    public const int CapacitePlaces = 100;

    public string Numero { get; set; } = "";
    public string Nom { get; set; } = "";
    public string Description { get; set; } = "";
    public string Adresse { get; set; } = "";
    public int Capacite { get; set; } = CapacitePlaces;
    public decimal TarifHoraireSemaine { get; set; }
    public decimal TarifHoraireFinSemaine { get; set; }
    public decimal PlafondSemaine { get; set; }
    public decimal PlafondFinSemaine { get; set; }

    public void ModifierTarifs(decimal heureSemaine, decimal heureFinSemaine, decimal plafondSemaine, decimal plafondFinSemaine)
    {
        if (heureSemaine < 0 || heureFinSemaine < 0 || plafondSemaine < 0 || plafondFinSemaine < 0)
            throw new ArgumentException("Les tarifs et les plafonds doivent être positifs ou nuls.");
        TarifHoraireSemaine = decimal.Round(heureSemaine, 2);
        TarifHoraireFinSemaine = decimal.Round(heureFinSemaine, 2);
        PlafondSemaine = decimal.Round(plafondSemaine, 2);
        PlafondFinSemaine = decimal.Round(plafondFinSemaine, 2);
    }

    public GrilleTarif GrilleEnVigueur() => new(TarifHoraireSemaine, TarifHoraireFinSemaine, PlafondSemaine, PlafondFinSemaine);
}

public readonly record struct GrilleTarif(
    decimal TarifHoraireSemaine,
    decimal TarifHoraireFinSemaine,
    decimal PlafondSemaine,
    decimal PlafondFinSemaine);
