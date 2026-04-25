namespace Lab06_Avilcape.Repository.Implements
{
    public interface IUnitOfWork
    {
        IRepository<T> Repository<T>() where T : class;

        Task<int> Complete();
    }
}