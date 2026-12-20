using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VolunteerApp.Domain.Generics;

namespace VolunteerApp.Data.Repositories;

/// <summary>Реализация обобщённого репозитория.</summary>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _set;

    public Repository(AppDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => _set.ToListAsync();
    public Task<T?> GetByIdAsync(int id) => _set.FindAsync(id).AsTask();

    public async Task AddAsync(T entity)
    {
        _set.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var e = await _set.FindAsync(id);
        if (e != null)
        {
            _set.Remove(e);
            await _context.SaveChangesAsync();
        }
    }

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        _set.Where(predicate).ToListAsync();
}