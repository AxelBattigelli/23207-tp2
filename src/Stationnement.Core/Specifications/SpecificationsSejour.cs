using Stationnement.Core.Entities;

namespace Stationnement.Core.Specifications;

public sealed class SejoursQuiOccupent : BaseSpecification<Sejour>
{
    public SejoursQuiOccupent()
        : base(s => !s.PassageSortie && (s.PassageEntree || s.BarriereEntreeOuverte))
    {
    }
}

public sealed class SejourParTicket : BaseSpecification<Sejour>
{
    public SejourParTicket(string numero)
        : base(s => s.NumeroTicket == numero)
    {
    }
}

public sealed class SejourOuvertParAbonnement : BaseSpecification<Sejour>
{
    public SejourOuvertParAbonnement(int abonnementId)
        : base(s => s.AbonnementId == abonnementId && s.PassageEntree && !s.PassageSortie)
    {
    }
}

public sealed class SejourEntreeReservee : BaseSpecification<Sejour>
{
    public SejourEntreeReservee(int abonnementId)
        : base(s => s.AbonnementId == abonnementId && !s.PassageSortie)
    {
    }
}

public sealed class SejoursEntresEntre : BaseSpecification<Sejour>
{
    public SejoursEntresEntre(DateTime debut, DateTime fin)
        : base(s => s.DateEntree >= debut && s.DateEntree < fin)
    {
    }
}

public sealed class SejoursPayesEntre : BaseSpecification<Sejour>
{
    public SejoursPayesEntre(DateTime debut, DateTime fin)
        : base(s => s.DatePaiement != null && s.DatePaiement >= debut && s.DatePaiement < fin)
    {
    }
}

public sealed class AbonnementParCarte : BaseSpecification<Abonnement>
{
    public AbonnementParCarte(string numero)
        : base(a => a.NumeroCarte == numero)
    {
    }
}

public sealed class GestionnaireParCourriel : BaseSpecification<Gestionnaire>
{
    public GestionnaireParCourriel(string courriel)
        : base(g => g.Courriel.ToLower() == courriel.ToLower())
    {
    }
}
