using Stationnement.Core.Entities;
using Stationnement.Core.Interfaces;
using Stationnement.Core.Modeles;
using Stationnement.Core.Specifications;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Services;

public sealed class GestionStationnementService : IGestionStationnement
{
    readonly IRepository<ParcStationnement> _parcs;
    readonly IRepository<Sejour> _sejours;
    readonly IRepository<Gestionnaire> _gestionnaires;
    readonly IAccesStationnement _acces;
    readonly IHorloge _horloge;

    public GestionStationnementService(
        IRepository<ParcStationnement> parcs,
        IRepository<Sejour> sejours,
        IRepository<Gestionnaire> gestionnaires,
        IAccesStationnement acces,
        IHorloge horloge)
    {
        _parcs = parcs;
        _sejours = sejours;
        _gestionnaires = gestionnaires;
        _acces = acces;
        _horloge = horloge;
    }

    public Resultat<SessionGestionnaire> Authentifier(string courriel, string motDePasse)
    {
        var cle = (courriel ?? "").Trim();
        var gestionnaire = _gestionnaires.List(new GestionnaireParCourriel(cle)).FirstOrDefault();
        if (gestionnaire == null || !gestionnaire.Authentifier(cle, motDePasse ?? ""))
            return Resultat<SessionGestionnaire>.Echec("Courriel ou mot de passe refusé.");

        return Resultat<SessionGestionnaire>.Succes(new SessionGestionnaire(
            gestionnaire.Nom, gestionnaire.Courriel, gestionnaire.Matricule,
            gestionnaire.Telephone, gestionnaire.Adresse, _horloge.Maintenant()));
    }

    public EtatParc ConsulterEtat() => _acces.Etat();

    public Resultat<EtatParc> ModifierTarifs(decimal heureSemaine, decimal heureFinSemaine, decimal plafondSemaine, decimal plafondFinSemaine)
    {
        var parc = _parcs.ListAll().FirstOrDefault()
            ?? throw new InvalidOperationException("Aucun stationnement n'est enregistré.");
        try
        {
            parc.ModifierTarifs(heureSemaine, heureFinSemaine, plafondSemaine, plafondFinSemaine);
        }
        catch (ArgumentException ex)
        {
            return Resultat<EtatParc>.Echec(ex.Message);
        }

        _parcs.Update(parc);
        return Resultat<EtatParc>.Succes(_acces.Etat(), "Tarifs enregistrés. Les séjours déjà commencés conservent la grille de leur entrée.");
    }

    public EtatStatistique ConsulterStatistiques(PeriodeStatistique periode)
    {
        var maintenant = _horloge.Maintenant();
        var (debut, fin, libelle) = Bornes(periode, maintenant);
        var entrees = _sejours.List(new SejoursEntresEntre(debut, fin));
        var paiements = _sejours.List(new SejoursPayesEntre(debut, fin));
        var debit = paiements.Where(s => s.ModePaiement == "Débit").ToList();
        var credit = paiements.Where(s => s.ModePaiement == "Crédit").ToList();
        var lignes = paiements
            .OrderBy(s => s.DatePaiement)
            .Select(s => new LignePaiement(s.DatePaiement!.Value, s.ModePaiement ?? "", s.MontantPaye ?? 0m))
            .ToList();

        return new EtatStatistique(
            libelle,
            debut,
            fin,
            paiements.Sum(s => s.MontantPaye ?? 0m),
            entrees.Count(s => s.NumeroTicket != null),
            entrees.Count(s => s.AbonnementId != null),
            debit.Sum(s => s.MontantPaye ?? 0m),
            credit.Sum(s => s.MontantPaye ?? 0m),
            debit.Count,
            credit.Count,
            lignes);
    }

    public static (DateTime Debut, DateTime Fin, string Libelle) Bornes(PeriodeStatistique periode, DateTime instant)
    {
        var jour = instant.Date;
        return periode switch
        {
            PeriodeStatistique.Semaine => Semaine(jour),
            PeriodeStatistique.Mois => (new DateTime(jour.Year, jour.Month, 1), new DateTime(jour.Year, jour.Month, 1).AddMonths(1), instant.ToString("MMMM yyyy")),
            _ => (jour, jour.AddDays(1), jour.ToString("dddd d MMMM yyyy"))
        };
    }

    static (DateTime Debut, DateTime Fin, string Libelle) Semaine(DateTime jour)
    {
        var decalage = ((int)jour.DayOfWeek + 6) % 7;
        var lundi = jour.AddDays(-decalage);
        var dimanche = lundi.AddDays(6);
        return (lundi, lundi.AddDays(7), $"Semaine du {lundi:d MMMM} au {dimanche:d MMMM yyyy}");
    }
}
