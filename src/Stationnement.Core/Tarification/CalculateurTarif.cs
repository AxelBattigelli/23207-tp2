using Stationnement.Core.Entities;

namespace Stationnement.Core.Tarification;

/// <summary>
/// Chaque heure commencée est due. Le tarif de l'heure est celui du type de jour
/// à l'instant où l'heure commence, figé sur le séjour à l'entrée.
/// Les heures sont groupées par blocs de 24 h à partir de l'entrée.
/// Le plafond du bloc est celui du type de jour au début du bloc.
/// </summary>
public static class CalculateurTarif
{
    public static decimal Calculer(DateTime entree, DateTime sortie, GrilleTarif grille)
    {
        if (sortie <= entree)
            return 0m;

        decimal total = 0m;
        var debutBloc = entree;
        while (debutBloc < sortie)
        {
            var finBloc = debutBloc.AddHours(24);
            var fin = finBloc < sortie ? finBloc : sortie;
            decimal brut = 0m;
            var heure = debutBloc;
            while (heure < fin)
            {
                brut += EstFinDeSemaine(heure) ? grille.TarifHoraireFinSemaine : grille.TarifHoraireSemaine;
                heure = heure.AddHours(1);
            }

            var plafond = EstFinDeSemaine(debutBloc) ? grille.PlafondFinSemaine : grille.PlafondSemaine;
            total += brut > plafond ? plafond : brut;
            debutBloc = finBloc;
        }

        return decimal.Round(total, 2);
    }

    public static bool EstFinDeSemaine(DateTime instant) =>
        instant.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    public static string FormaterDuree(DateTime entree, DateTime sortie)
    {
        if (sortie < entree)
            sortie = entree;
        var duree = sortie - entree;
        return $"{(int)duree.TotalHours:00}:{duree.Minutes:00}";
    }
}
