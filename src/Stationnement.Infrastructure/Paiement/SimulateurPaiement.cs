using Stationnement.Core.Interfaces;

namespace Stationnement.Infrastructure.Paiement;

/// <summary>
/// Simulateur local. Un numéro dont les chiffres se terminent par 0000 est refusé.
/// Les autres numéros d'au moins 12 chiffres sont acceptés.
/// </summary>
public sealed class SimulateurPaiement : ISystemePaiement
{
    public ResultatAutorisation Autoriser(DemandePaiement demande)
    {
        var chiffres = new string((demande.NumeroCarte ?? "").Where(char.IsDigit).ToArray());
        if (chiffres.Length < 12)
            return new ResultatAutorisation(false, "Numéro de carte incomplet.");
        if (chiffres.EndsWith("0000", StringComparison.Ordinal))
            return new ResultatAutorisation(false, "Paiement refusé par le simulateur (carte de test se terminant par 0000).");
        if (demande.Montant < 0)
            return new ResultatAutorisation(false, "Montant invalide.");
        return new ResultatAutorisation(true, "Autorisation accordée.");
    }
}
