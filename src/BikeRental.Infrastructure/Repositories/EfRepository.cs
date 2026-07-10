using BikeRental.Domain.Ports;
using BikeRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Infrastructure.Repositories;

/// <summary>
/// Adaptador genérico de persistencia basado en EF Core que implementa el puerto <see cref="IRepository{T}"/>.
/// </summary>
public class EfRepository<T>(BikeRentalDbContext context) : IRepository<T> where T : class
{
    protected readonly BikeRentalDbContext Context = context;
    protected readonly DbSet<T> Set = context.Set<T>();

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().ToListAsync(ct);

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await Set.FindAsync([id], ct);

    public virtual async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await Set.AddAsync(entity, ct);
        await Context.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task<bool> UpdateAsync(T entity, CancellationToken ct = default)
    {
        Set.Update(entity);
        await Context.SaveChangesAsync(ct);
        return true;
    }

    public virtual async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await Set.FindAsync([id], ct);
        if (entity is null) return false;

        Set.Remove(entity);
        await Context.SaveChangesAsync(ct);
        return true;
    }
}
