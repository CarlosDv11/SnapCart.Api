using Microsoft.EntityFrameworkCore;
using SnapCart.Api.Data;
using SnapCart.Api.Repositories.Interfaces;

namespace SnapCart.Api.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly AppDbContext _appDbContext;
    public GenericRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _appDbContext.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _appDbContext.Set<T>().FindAsync(id);
    }

    public async Task<T> AddAsync(T entity)
    {
        await _appDbContext.Set<T>().AddAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _appDbContext.Entry(entity).State = EntityState.Modified;
    }

    public async Task RemoveAsync(T entity)
    {
         _appDbContext.Set<T>().Remove(entity);
    }
    public async Task SaveAsync()
    {
        await _appDbContext.SaveChangesAsync();
    }
}
