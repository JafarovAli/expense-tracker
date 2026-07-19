using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext context;
    protected readonly DbSet<T> dbSet;

    public GenericRepository(AppDbContext context)
    {
        this.context = context;
        dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id) => await dbSet.FindAsync(id);

    public async Task<List<T>> GetAllAsync() => await dbSet.ToListAsync();

    public IQueryable<T> Query() => dbSet.AsQueryable();

    public async Task AddAsync(T entity) => await dbSet.AddAsync(entity);

    public void Update(T entity) => dbSet.Update(entity);

    public void Delete(T entity) => dbSet.Remove(entity);
}