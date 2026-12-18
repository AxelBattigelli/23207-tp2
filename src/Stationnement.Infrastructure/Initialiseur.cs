using Stationnement.Core.Entities;

namespace Stationnement.Infrastructure;

public static class Initialiseur
{
    public const string CourrielGestionnaire = "isabelle.morin@stationnement.exemple";
    public const string MotDePasseGestionnaire = "Stationnement1";
    public const string CarteValide = "A-3391";
    public const string CarteExpiree = "A-0002";

    public static void Preparer(StationnementContext contexte)
    {
        contexte.Database.EnsureCreated();
        if (contexte.Parcs.Any())
            return;

        contexte.Parcs.Add(new ParcStationnement
        {
            Numero = "ST-01",
            Nom = "Stationnement Centre-ville",
            Description = "Stationnement souterrain, deux niveaux",
            Adresse = "125, rue Saint-Germain, Rimouski",
            Capacite = ParcStationnement.CapacitePlaces,
            TarifHoraireSemaine = 5m,
            TarifHoraireFinSemaine = 3m,
            PlafondSemaine = 20m,
            PlafondFinSemaine = 15m
        });

        contexte.Gestionnaires.Add(new Gestionnaire
        {
            Nom = "Isabelle Morin",
            Courriel = CourrielGestionnaire,
            MotDePasse = MotDePasseGestionnaire,
            Matricule = "EMP-0142",
            Telephone = "418 555-0190",
            Adresse = "42, rue de l'Évêché, Rimouski"
        });

        contexte.Abonnements.Add(new Abonnement
        {
            NumeroCarte = CarteValide,
            Titulaire = "Camille Bergeron",
            Adresse = "18, avenue des Érables, Rimouski",
            Cellulaire = "418 555-0148",
            Expiration = new DateTime(2027, 3, 31)
        });

        contexte.Abonnements.Add(new Abonnement
        {
            NumeroCarte = CarteExpiree,
            Titulaire = "Luc Tremblay",
            Adresse = "9, rue du Havre, Rimouski",
            Cellulaire = "418 555-0177",
            Expiration = new DateTime(2020, 1, 1)
        });

        contexte.SaveChanges();
    }
}
