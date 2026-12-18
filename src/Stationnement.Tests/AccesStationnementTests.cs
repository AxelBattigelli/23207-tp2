using Stationnement.Core.Entities;
using Stationnement.Core.Services;

namespace Stationnement.Tests;

public class AccesStationnementTests
{
    [Fact]
    public void PaiementRefusePuisAccepte()
    {
        var (service, horloge, paiement) = Nouveau();
        horloge.Instant = new DateTime(2026, 12, 7, 10, 0, 0);
        var ticket = service.EntrerAvecTicket().Valeur!;
        service.ConfirmerPassage(ticket.SejourId, "entrée");
        horloge.Instant = horloge.Instant.AddHours(2);

        paiement.Accepter = false;
        var refus = service.Payer(ticket.Numero, "4242424242424242", "Crédit");
        Assert.False(refus.Ok);
        Assert.True(service.LireTicket(ticket.Numero).Ok);

        paiement.Accepter = true;
        var recu = service.Payer(ticket.Numero, "4242424242424242", "Crédit");
        Assert.True(recu.Ok);
        Assert.Equal(10m, recu.Valeur!.Montant);
        Assert.False(service.LireTicket(ticket.Numero).Ok);

        var avant = service.Etat().Presents;
        service.ConfirmerPassage(ticket.SejourId, "sortie");
        Assert.Equal(avant - 1, service.Etat().Presents);
        Assert.False(service.ConfirmerPassage(ticket.SejourId, "sortie").Ok);
    }

    [Fact]
    public void CarteExpireeEtInconnueSontRefusees()
    {
        var (service, _, _) = Nouveau();
        Assert.False(service.EntrerAvecCarte("A-0002").Ok);
        Assert.False(service.EntrerAvecCarte("ZZ-9").Ok);
        Assert.Equal(0, service.Etat().Presents);
    }

    [Fact]
    public void EntreeRefuseeACapacite()
    {
        var (service, _, _) = Nouveau(capacite: 1);
        var ticket = service.EntrerAvecTicket().Valeur!;
        service.ConfirmerPassage(ticket.SejourId, "entrée");
        Assert.True(service.Etat().Complet);
        Assert.False(service.EntrerAvecTicket().Ok);
        Assert.False(service.EntrerAvecCarte("A-3391").Ok);
    }

    [Fact]
    public void AbonnementSortSansPaiement()
    {
        var (service, horloge, _) = Nouveau();
        horloge.Instant = new DateTime(2026, 12, 8, 9, 0, 0);
        var entree = service.EntrerAvecCarte("A-3391").Valeur!;
        service.ConfirmerPassage(entree.SejourId, "entrée");
        var sortie = service.SortirAvecCarte("A-3391");
        Assert.True(sortie.Ok);
        Assert.Equal(1, service.Etat().Presents);
        service.ConfirmerPassage(entree.SejourId, "sortie");
        Assert.Equal(0, service.Etat().Presents);
    }

    static (AccesStationnementService Service, HorlogeFixe Horloge, PaiementScript Paiement) Nouveau(int capacite = 100)
    {
        var parcs = new Memoire<ParcStationnement>();
        parcs.Add(new ParcStationnement
        {
            Numero = "ST-01",
            Nom = "Test",
            Capacite = capacite,
            TarifHoraireSemaine = 5m,
            TarifHoraireFinSemaine = 3m,
            PlafondSemaine = 20m,
            PlafondFinSemaine = 15m
        });
        var abonnements = new Memoire<Abonnement>();
        abonnements.Add(new Abonnement { NumeroCarte = "A-3391", Titulaire = "Camille", Expiration = new DateTime(2027, 3, 31) });
        abonnements.Add(new Abonnement { NumeroCarte = "A-0002", Titulaire = "Luc", Expiration = new DateTime(2020, 1, 1) });
        var horloge = new HorlogeFixe { Instant = new DateTime(2026, 12, 7, 10, 0, 0) };
        var paiement = new PaiementScript();
        var service = new AccesStationnementService(parcs, new Memoire<Sejour>(), abonnements, paiement, horloge);
        return (service, horloge, paiement);
    }
}
