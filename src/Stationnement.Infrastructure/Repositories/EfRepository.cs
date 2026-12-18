using Microsoft.EntityFrameworkCore;
using Stationnement.SharedKernel;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Infrastructure.Repositories;

public class EfRepository<T> : IRepository<T>, IAsyncRepository<T> where T : BaseEntity, IAggregateRoot
{
    readonly StationnementContext _contexte;

    public EfRepository(StationnementContext contexte) => _contexte = contexte;

    public T? GetById(int id) => _contexte.Set<T>().Find(id);

    public IReadOnlyList<T> ListAll() => _contexte.Set<T>().ToList();

    public IReadOnlyList<T> List(ISpecification<T> spec) => Appliquer(spec).ToList();

    public T Add(T entity)
    {
        _contexte.Set<T>().Add(entity);
        _contexte.SaveChanges();
        return entity;
    }

    public int Update(T entity)
    {
        _contexte.Entry(entity).State = EntityState.Modified;
        return _contexte.SaveChanges();
    }

    public int Delete(T entity)
    {
        _contexte.Set<T>().Remove(entity);
        return _contexte.SaveChanges();
    }

    public int Count(ISpecification<T> spec) => Appliquer(spec).Count();

    public Task<T?> GetByIdAsync(int id) => _contexte.Set<T>().FindAsync(id).AsTask();

    public async Task<IReadOnlyList<T>> ListAllAsync() => await _contexte.Set<T>().ToListAsync();

    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec) => await Appliquer(spec).ToListAsync();

    public async Task<T> AddAsync(T entity)
    {
        await _contexte.Set<T>().AddAsync(entity);
        await _contexte.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _contexte.Entry(entity).State = EntityState.Modified;
        await _contexte.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _contexte.Set<T>().Remove(entity);
        await _contexte.SaveChangesAsync();
    }

    public Task<int> CountAsync(ISpecification<T> spec) => Appliquer(spec).CountAsync();

    IQueryable<T> Appliquer(ISpecification<T> spec) =>
        SpecificationEvaluator<T>.GetQuery(_contexte.Set<T>().AsQueryable(), spec);
}
