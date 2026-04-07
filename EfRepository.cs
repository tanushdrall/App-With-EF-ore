using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public EfRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _dbSet.ToListAsync();


    public async Task<T> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();
}
//    public IEnumerable<T> GetAll()
//    {
//        throw new NotImplementedException();
//    }

//    public T GetById(int id)
//    {
//        throw new NotImplementedException();
//    }

//    public void Add(T entity)
//    {
//        throw new NotImplementedException();
//    }

//    public void Update(T entity)
//    {
//        throw new NotImplementedException();
//    }

//    public void Delete(T entity)
//    {
//        throw new NotImplementedException();
//    }

//    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
//    {
//        throw new NotImplementedException();
//    }
//}