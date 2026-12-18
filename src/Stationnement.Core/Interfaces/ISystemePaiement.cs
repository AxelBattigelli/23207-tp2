namespace Stationnement.Core.Interfaces;

public interface ISystemePaiement
{
    ResultatAutorisation Autoriser(DemandePaiement demande);
}

public sealed record DemandePaiement(decimal Montant, string NumeroCarte, string Mode);

public sealed record ResultatAutorisation(bool Acceptee, string Message);
