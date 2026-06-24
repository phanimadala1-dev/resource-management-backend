using System.Threading.Tasks;
using Resource_Management.DTOs.Auth;

namespace Resource_Management.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
