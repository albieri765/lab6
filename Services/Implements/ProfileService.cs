using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository.Implements;

namespace Lab06_Avilcape.Services.Implements
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _uow;

        public ProfileService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<User?> GetProfile(string username)
        {
            var users = await _uow.Repository<User>()
                .FindAsync(u => u.Username == username);

            return users.FirstOrDefault();
        }
    }
}