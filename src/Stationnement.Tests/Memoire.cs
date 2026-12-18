using System.Linq.Expressions;
using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Tests;

sealed class Memoire<T> : IRepository<T> where T : BaseEntity, IAggregateRoot
{
    readonly List<T> _elements = new();
    int _prochain = 1;

    public T? GetById(int id) => _elements.FirstOrDefault(e => e.Id == id);
    public IReadOnlyList<T> ListAll() => _elements.ToList();

    public IReadOnlyList<T> List(ISpecification<T> spec)
    {
        if (spec.Criteria == null)
            return ListAll();
        var filtre = spec.Criteria.Compile();
        return _elements.Where(filtre).ToList();
    }

    public T Add(T entity)
    {
        entity.Id = _prochain++;
        _elements.Add(entity);
        return entity;
    }

    public int Update(T entity) => 1;
    public int Delete(T entity) => _elements.Remove(entity) ? 1 : 0;
    public int Count(ISpecification<T> spec) => List(spec).Count;
}

sealed class HorlogeFixe : Core.Interfaces.IHorloge
{
    public DateTime Instant { get; set; }
    public DateTime Maintenant() => Instant;
}

sealed class PaiementScript : Core.Interfaces.ISystemePaiement
{
    public bool Accepter { get; set; } = true;

    public Core.Interfaces.ResultatAutorisation Autoriser(Core.Interfaces.DemandePaiement demande) =>
        Accepter
            ? new(true, "ok")
            : new(false, "refusé");
}
