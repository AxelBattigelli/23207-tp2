using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Entities;

public class Abonnement : BaseEntity, IAggregateRoot
{
    public string NumeroCarte { get; set; } = "";
    public string Titulaire { get; set; } = "";
    public string Adresse { get; set; } = "";
    public string Cellulaire { get; set; } = "";
    public DateTime Expiration { get; set; }

    public bool EstValide(DateTime instant) => Expiration.Date >= instant.Date;
}
