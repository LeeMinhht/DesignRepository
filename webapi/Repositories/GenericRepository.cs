using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Context;

namespace webapi.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T: class
    {
        private readonly MyDBContext _dbContext;

        public GenericRepository(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            var result = _dbContext.Set<T>().AsNoTracking().ToList();
            return await Task.FromResult(result);
        }
        public virtual async Task<T> CreateAsync(T entity)
        {
            var result = await _dbContext.Set<T>().AddAsync(entity);
            return result.Entity;
        }


        public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> expression)
        {
            var result = _dbContext.Set<T>().Where(expression).ToList();
            return await Task.FromResult(result);
        }

        public virtual async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            var result = _dbContext.Set<T>().FirstOrDefault(expression);
            return await Task.FromResult(result);
        }


        
        public virtual async Task<T> GetByIdAsync<V>(V id)
        {
            var result = await _dbContext.Set<T>().FindAsync(id);
            return await Task.FromResult(result);
        }

        public virtual async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public virtual async Task<T> UpdateAsync<V>(V key, object entity)
        {
            if (entity == null)
                return null;

            T existing = _dbContext.Set<T>().Find(key);

            if (existing != null)
            {
                _dbContext.Entry(existing).CurrentValues.SetValues(entity);
                _dbContext.SaveChanges();
            }

            return existing;
        }

        public virtual async Task<bool> DeleteAsync<V>(V id)
        {
            T entity = await _dbContext.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _dbContext.Set<T>().Remove(entity);
                return true;
            }
            return false;
        }

        public int GetCount()
        {
            var result = _dbContext.Set<T>().AsNoTracking().ToList();
            return result.Count;
        }
    }
}
