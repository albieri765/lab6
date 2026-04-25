using Lab06_Avilcape.Models;

namespace Lab06_Avilcape.Services
{
    public interface IAdminService
    {
        Task<IEnumerable<User>> GetUsers();
    }
}