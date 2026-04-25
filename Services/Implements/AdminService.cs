using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository.Implements;
using Lab06_Avilcape.Services;

namespace Lab06_Avilcape.Services.Implements
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _uow.Repository<User>().GetAllAsync();
        }
    }
}