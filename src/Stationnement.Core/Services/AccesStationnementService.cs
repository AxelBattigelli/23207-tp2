using Stationnement.Core.Entities;
using Stationnement.Core.Interfaces;
using Stationnement.Core.Modeles;
using Stationnement.Core.Specifications;
using Stationnement.Core.Tarification;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Services;

public sealed class AccesStationnementService : IAccesStationnement
{
    readonly IRepository<ParcStationnement> _parcs;
    readonly IRepository<Sejour> _sejours;
    readonly IRepository<Abonnement> _abonnements;
    readonly ISystemePaiement _paiement;
    readonly IHorloge _horloge;

    public AccesStationnementService(
        IRepository<ParcStationnement> parcs,
        IRepository<Sejour> sejours,
        IRepository<Abonnement> abonnements,
        ISystemePaiement paiement,
        IHorloge horloge)
    {
        _parcs = parcs;
        _sejours = sejours;
        _abonnements = abonnements;
        _paiement = paiement;
        _horloge = horloge;
    }

    public EtatParc Etat()
    {
        var parc = Parc();
        var sejours = _sejours.ListAll();
        var presents = sejours.Count(s => s.PassageEntree && !s.PassageSortie);
        var libres = Math.Max(0, parc.Capacite - presents);
        return new EtatParc(
            parc.Nom, parc.Numero, parc.Description, parc.Adresse, parc.Capacite,
            presents, libres, presents >= parc.Capacite,
            parc.TarifHoraireSemaine, parc.TarifHoraireFinSemaine, parc.PlafondSemaine, parc.PlafondFinSemaine,
            sejours.Any(s => s.BarriereEntreeOuverte),
            sejours.Any(s => s.BarriereSortieOuverte));
    }

    public Resultat<TicketEmis> EntrerAvecTicket()
    {
        var parc = Parc();
        if (Complet())
            return Resultat<TicketEmis>.Echec("Le stationnement est complet. Aucun ticket n'est émis.");

        var entree = _horloge.Maintenant();
        var numero = "T-" + entree.ToString("yyyyMMdd-HHmmss-fff");
        var sejour = _sejours.Add(Sejour.NouveauTicket(parc, entree, numero));
        return Resultat<TicketEmis>.Succes(new TicketEmis(sejour.Id, numero, entree, parc.Nom));
    }

    public Resultat<EntreeAbonnement> EntrerAvecCarte(string numeroCarte)
    {
        var parc = Parc();
        if (Complet())
            return Resultat<EntreeAbonnement>.Echec("Le stationnement est complet. La carte est refusée.");

        var carte = TrouverCarte(numeroCarte);
        if (carte == null)
            return Resultat<EntreeAbonnement>.Echec("Carte inconnue. La barrière reste baissée.");
        var maintenant = _horloge.Maintenant();
        if (!carte.EstValide(maintenant))
            return Resultat<EntreeAbonnement>.Echec($"L'abonnement {carte.NumeroCarte} est expiré depuis le {carte.Expiration:d}. La barrière reste baissée.");
        if (_sejours.List(new SejourEntreeReservee(carte.Id)).Count > 0)
            return Resultat<EntreeAbonnement>.Echec("Cette carte a déjà une entrée en cours.");

        var sejour = _sejours.Add(Sejour.NouvelAbonnement(parc, maintenant, carte.Id));
        return Resultat<EntreeAbonnement>.Succes(new EntreeAbonnement(
            sejour.Id, carte.NumeroCarte, carte.Titulaire, carte.Adresse, carte.Cellulaire, carte.Expiration, maintenant));
    }

    public Resultat<PassageConfirme> ConfirmerPassage(int sejourId, string sens)
    {
        var sejour = _sejours.GetById(sejourId);
        if (sejour == null)
            return Resultat<PassageConfirme>.Echec("Séjour introuvable.");

        if (sens == "entrée")
        {
            if (!sejour.PassageEntree && !sejour.BarriereEntreeOuverte)
                return Resultat<PassageConfirme>.Echec("La barrière d'entrée n'est pas levée.");
            sejour.ConfirmerPassageEntree();
        }
        else
        {
            if (sejour.PassageSortie)
                return Resultat<PassageConfirme>.Echec("Le passage de sortie a déjà été compté.");
            if (!sejour.BarriereSortieOuverte)
                return Resultat<PassageConfirme>.Echec("La barrière de sortie est baissée.");
            sejour.ConfirmerPassageSortie(_horloge.Maintenant());
        }

        _sejours.Update(sejour);
        var etat = Etat();
        return Resultat<PassageConfirme>.Succes(new PassageConfirme(etat.Presents, etat.Capacite, sens));
    }

    public Resultat<MontantDu> LireTicket(string numeroTicket)
    {
        var sejour = TrouverTicket(numeroTicket, out var erreur);
        if (sejour == null)
            return Resultat<MontantDu>.Echec(erreur);

        var calcul = _horloge.Maintenant();
        var montant = CalculateurTarif.Calculer(sejour.DateEntree, calcul, sejour.Grille);
        return Resultat<MontantDu>.Succes(new MontantDu(
            sejour.Id,
            sejour.NumeroTicket!,
            sejour.DateEntree,
            calcul,
            montant,
            CalculateurTarif.FormaterDuree(sejour.DateEntree, calcul),
            sejour.TarifHoraireSemaine,
            sejour.TarifHoraireFinSemaine,
            sejour.PlafondSemaine,
            sejour.PlafondFinSemaine));
    }

    public Resultat<RecuPaiement> Payer(string numeroTicket, string numeroCarte, string mode)
    {
        if (mode is not ("Débit" or "Crédit"))
            return Resultat<RecuPaiement>.Echec("Choisissez le débit ou le crédit.");

        var sejour = TrouverTicket(numeroTicket, out var erreur);
        if (sejour == null)
            return Resultat<RecuPaiement>.Echec(erreur);

        var calcul = _horloge.Maintenant();
        var montant = CalculateurTarif.Calculer(sejour.DateEntree, calcul, sejour.Grille);
        var autorisation = _paiement.Autoriser(new DemandePaiement(montant, numeroCarte, mode));
        if (!autorisation.Acceptee)
            return Resultat<RecuPaiement>.Echec(autorisation.Message + " La barrière reste baissée. Vous pouvez réessayer.");

        var recu = "R-" + calcul.ToString("yyyyMMdd-HHmmss");
        var masquee = Masquer(numeroCarte);
        sejour.EnregistrerPaiement(montant, mode, masquee, recu, calcul);
        _sejours.Update(sejour);
        return Resultat<RecuPaiement>.Succes(new RecuPaiement(sejour.Id, recu, sejour.NumeroTicket!, montant, mode, masquee, calcul));
    }

    public Resultat<SortieAbonnement> SortirAvecCarte(string numeroCarte)
    {
        var carte = TrouverCarte(numeroCarte);
        if (carte == null)
            return Resultat<SortieAbonnement>.Echec("Carte inconnue. La barrière reste baissée.");
        var maintenant = _horloge.Maintenant();
        if (!carte.EstValide(maintenant))
            return Resultat<SortieAbonnement>.Echec("Carte expirée. La barrière reste baissée.");

        var ouvert = _sejours.List(new SejourOuvertParAbonnement(carte.Id)).FirstOrDefault();
        if (ouvert == null)
            return Resultat<SortieAbonnement>.Echec("Aucune entrée ouverte ne correspond à cet abonnement. La barrière reste baissée.");

        ouvert.DateSortie = maintenant;
        ouvert.AutoriserSortie();
        _sejours.Update(ouvert);
        return Resultat<SortieAbonnement>.Succes(new SortieAbonnement(ouvert.Id, carte.NumeroCarte, carte.Titulaire, ouvert.DateEntree, maintenant));
    }

    ParcStationnement Parc() =>
        _parcs.ListAll().FirstOrDefault()
        ?? throw new InvalidOperationException("Aucun stationnement n'est enregistré.");

    bool Complet() =>
        _sejours.ListAll().Count(s => s.PassageEntree && !s.PassageSortie) >= Parc().Capacite;

    Abonnement? TrouverCarte(string numero)
    {
        var cle = (numero ?? "").Trim();
        if (cle.Length == 0)
            return null;
        return _abonnements.List(new AbonnementParCarte(cle)).FirstOrDefault();
    }

    Sejour? TrouverTicket(string numero, out string erreur)
    {
        erreur = "";
        var cle = (numero ?? "").Trim();
        var sejour = _sejours.List(new SejourParTicket(cle)).FirstOrDefault();
        if (sejour == null)
        {
            erreur = "Ticket inconnu. La barrière reste baissée.";
            return null;
        }
        if (!sejour.PassageEntree)
        {
            erreur = "Ce ticket n'a pas encore franchi l'entrée.";
            return null;
        }
        if (sejour.PassageSortie || sejour.TicketInvalide || sejour.DatePaiement != null)
        {
            erreur = "Ce ticket a déjà été utilisé. La barrière reste baissée.";
            return null;
        }
        return sejour;
    }

    static string Masquer(string numero)
    {
        var chiffres = new string((numero ?? "").Where(char.IsDigit).ToArray());
        if (chiffres.Length < 4)
            return "****";
        return "**** " + chiffres[^4..];
    }
}
