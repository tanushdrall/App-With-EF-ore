
using System.Linq.Expressions;

public interface IRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);

    //Expression Added for CRUD operations  
    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    
}