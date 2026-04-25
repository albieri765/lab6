using Lab06_Avilcape.Models;

namespace Lab06_Avilcape.Services
{
    public interface IProfileService
    {
        Task<User?> GetProfile(string username);
    }
}