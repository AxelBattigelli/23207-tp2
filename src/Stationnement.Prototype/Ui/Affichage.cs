using System.Globalization;

namespace Stationnement.Prototype.Ui;

public static class Affichage
{
    static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-CA");

    public static string Argent(decimal valeur) => valeur.ToString("0.00", Fr) + " $";

    public static string Quand(DateTime instant) => instant.ToString("d MMMM yyyy, HH:mm", Fr);

    public static bool ArgentSaisi(string? texte, out decimal valeur)
    {
        var brut = (texte ?? "").Replace("$", "").Replace(" ", "").Replace("\u00a0", "").Trim();
        if (brut.Contains(',') && brut.Contains('.'))
            brut = brut.Replace(" ", "");
        brut = brut.Replace(",", ".");
        return decimal.TryParse(brut, NumberStyles.Number, CultureInfo.InvariantCulture, out valeur) && valeur >= 0;
    }
}
