using Stationnement.Core.Entities;
using Stationnement.Core.Tarification;

namespace Stationnement.Tests;

public class CalculateurTarifTests
{
    static readonly GrilleTarif Grille = new(5m, 3m, 20m, 15m);

    [Fact]
    public void HeureCommenceeEstDue()
    {
        var entree = new DateTime(2026, 12, 7, 10, 0, 0);
        var montant = CalculateurTarif.Calculer(entree, entree.AddMinutes(90), Grille);
        Assert.Equal(10m, montant);
    }

    [Fact]
    public void PlafondDeSemaine()
    {
        var entree = new DateTime(2026, 12, 7, 8, 0, 0);
        var montant = CalculateurTarif.Calculer(entree, entree.AddHours(6), Grille);
        Assert.Equal(20m, montant);
    }

    [Fact]
    public void DeuxiemePeriodeDe24Heures()
    {
        var entree = new DateTime(2026, 12, 7, 8, 0, 0);
        var montant = CalculateurTarif.Calculer(entree, entree.AddHours(25), Grille);
        Assert.Equal(25m, montant);
    }

    [Fact]
    public void HeuresAChevalSurLaFinDeSemaine()
    {
        var entree = new DateTime(2026, 12, 11, 23, 0, 0);
        var montant = CalculateurTarif.Calculer(entree, new DateTime(2026, 12, 12, 1, 30, 0), Grille);
        Assert.Equal(11m, montant);
    }
}
