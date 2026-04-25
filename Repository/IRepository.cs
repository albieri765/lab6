using System.Linq.Expressions;

namespace Lab06_Avilcape.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        Task InsertAsync(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}