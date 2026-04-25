using System.Collections;
using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository;

namespace Lab06_Avilcape.Repository.Implements
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private Hashtable _repositories;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            _repositories = new Hashtable();
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T).Name;

            if (_repositories.ContainsKey(type))
                return (IRepository<T>)_repositories[type];

            var repositoryType = typeof(Repository<>);
            var repositoryInstance = Activator.CreateInstance(
                repositoryType.MakeGenericType(typeof(T)), _context
            );

            _repositories.Add(type, repositoryInstance);

            return (IRepository<T>)repositoryInstance;
        }

        public async Task<int> Complete()
        {
            return await _context.SaveChangesAsync();
        }
    }
}