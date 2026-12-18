using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Entities;

public class Sejour : BaseEntity, IAggregateRoot
{
    public string? NumeroTicket { get; set; }
    public int? AbonnementId { get; set; }
    public DateTime DateEntree { get; set; }
    public DateTime? DateSortie { get; set; }
    public bool PassageEntree { get; set; }
    public bool PassageSortie { get; set; }
    public bool BarriereEntreeOuverte { get; set; }
    public bool BarriereSortieOuverte { get; set; }
    public bool TicketInvalide { get; set; }
    public decimal TarifHoraireSemaine { get; set; }
    public decimal TarifHoraireFinSemaine { get; set; }
    public decimal PlafondSemaine { get; set; }
    public decimal PlafondFinSemaine { get; set; }
    public decimal? MontantPaye { get; set; }
    public string? ModePaiement { get; set; }
    public DateTime? DatePaiement { get; set; }
    public string? NumeroRecu { get; set; }
    public string? CarteMasquee { get; set; }

    public bool OccupeUnePlace => !PassageSortie && (PassageEntree || BarriereEntreeOuverte);

    public bool TicketUtilisable =>
        NumeroTicket != null && !TicketInvalide && DatePaiement == null && !PassageSortie && PassageEntree;

    public GrilleTarif Grille => new(TarifHoraireSemaine, TarifHoraireFinSemaine, PlafondSemaine, PlafondFinSemaine);

    public static Sejour NouveauTicket(ParcStationnement parc, DateTime entree, string numero)
    {
        var sejour = Nouveau(parc, entree);
        sejour.NumeroTicket = numero;
        return sejour;
    }

    public static Sejour NouvelAbonnement(ParcStationnement parc, DateTime entree, int abonnementId)
    {
        var sejour = Nouveau(parc, entree);
        sejour.AbonnementId = abonnementId;
        return sejour;
    }

    static Sejour Nouveau(ParcStationnement parc, DateTime entree) => new()
    {
        DateEntree = entree,
        BarriereEntreeOuverte = true,
        TarifHoraireSemaine = parc.TarifHoraireSemaine,
        TarifHoraireFinSemaine = parc.TarifHoraireFinSemaine,
        PlafondSemaine = parc.PlafondSemaine,
        PlafondFinSemaine = parc.PlafondFinSemaine
    };

    public void ConfirmerPassageEntree()
    {
        if (PassageEntree)
            return;
        PassageEntree = true;
        BarriereEntreeOuverte = false;
    }

    public void AutoriserSortie() => BarriereSortieOuverte = true;

    public void EnregistrerPaiement(decimal montant, string mode, string carteMasquee, string numeroRecu, DateTime instant)
    {
        MontantPaye = montant;
        ModePaiement = mode;
        CarteMasquee = carteMasquee;
        NumeroRecu = numeroRecu;
        DatePaiement = instant;
        TicketInvalide = true;
        BarriereSortieOuverte = true;
    }

    public void ConfirmerPassageSortie(DateTime instant)
    {
        if (PassageSortie)
            return;
        if (!BarriereSortieOuverte && DatePaiement == null && AbonnementId == null)
            throw new InvalidOperationException("La barrière de sortie n'est pas levée.");
        PassageSortie = true;
        BarriereSortieOuverte = false;
        DateSortie ??= instant;
    }
}
