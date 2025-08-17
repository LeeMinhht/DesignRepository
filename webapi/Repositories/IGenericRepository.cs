using System.Linq.Expressions;

namespace webapi.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync<V>(V key, object entity);
        Task<bool> DeleteAsync<V>(V entity);
        Task<T> GetByIdAsync<V>(V id);
        Task<List<T>> GetAllAsync();
        Task SaveChangesAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> expression);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        int GetCount();

    }
}
