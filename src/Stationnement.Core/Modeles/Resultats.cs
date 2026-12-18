namespace Stationnement.Core.Modeles;

public sealed record Resultat<T>(bool Ok, string Message, T? Valeur)
{
    public static Resultat<T> Succes(T valeur, string message = "") => new(true, message, valeur);
    public static Resultat<T> Echec(string message) => new(false, message, default);
}

public sealed record EtatParc(
    string Nom,
    string Numero,
    string Description,
    string Adresse,
    int Capacite,
    int Presents,
    int Libres,
    bool Complet,
    decimal TarifHoraireSemaine,
    decimal TarifHoraireFinSemaine,
    decimal PlafondSemaine,
    decimal PlafondFinSemaine,
    bool BarriereEntreeOuverte,
    bool BarriereSortieOuverte);

public sealed record TicketEmis(int SejourId, string Numero, DateTime Entree, string NomParc);

public sealed record EntreeAbonnement(
    int SejourId,
    string NumeroCarte,
    string Titulaire,
    string Adresse,
    string Cellulaire,
    DateTime Expiration,
    DateTime Entree);

public sealed record MontantDu(
    int SejourId,
    string Numero,
    DateTime Entree,
    DateTime Calcul,
    decimal Montant,
    string Duree,
    decimal TarifHoraireSemaine,
    decimal TarifHoraireFinSemaine,
    decimal PlafondSemaine,
    decimal PlafondFinSemaine);

public sealed record RecuPaiement(
    int SejourId,
    string NumeroRecu,
    string NumeroTicket,
    decimal Montant,
    string Mode,
    string CarteMasquee,
    DateTime Date);

public sealed record SortieAbonnement(
    int SejourId,
    string NumeroCarte,
    string Titulaire,
    DateTime Entree,
    DateTime Sortie);

public sealed record PassageConfirme(int Presents, int Capacite, string Sens);

public sealed record SessionGestionnaire(
    string Nom,
    string Courriel,
    string Matricule,
    string Telephone,
    string Adresse,
    DateTime Connexion);

public sealed record LignePaiement(DateTime Date, string Mode, decimal Montant);

public sealed record EtatStatistique(
    string LibellePeriode,
    DateTime Debut,
    DateTime Fin,
    decimal ChiffreAffaires,
    int VehiculesTicket,
    int VehiculesAbonnement,
    decimal MontantDebit,
    decimal MontantCredit,
    int NombreDebit,
    int NombreCredit,
    IReadOnlyList<LignePaiement> Paiements);

public enum PeriodeStatistique
{
    Jour,
    Semaine,
    Mois
}
