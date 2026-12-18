using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Core.Entities;

public class Gestionnaire : BaseEntity, IAggregateRoot
{
    public string Nom { get; set; } = "";
    public string Courriel { get; set; } = "";
    public string MotDePasse { get; set; } = "";
    public string Matricule { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Adresse { get; set; } = "";

    public bool Authentifier(string courriel, string motDePasse) =>
        string.Equals(Courriel, courriel?.Trim(), StringComparison.OrdinalIgnoreCase)
        && MotDePasse == motDePasse;
}
