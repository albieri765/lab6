using Lab06_Avilcape.DTOs.Auth;

namespace Lab06_Avilcape.Services
{
    public interface IAuthService
    {
        Task<string?> Login(LoginRequestDTO dto);
    }
}