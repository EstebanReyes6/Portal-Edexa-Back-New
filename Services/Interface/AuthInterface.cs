using Dropi_Dev.Models.CustomResponses;
using Tork.Models.DTOS.Request;

namespace Tork.Services.Interface
{
    public interface AuthInterface
    {
        Task<AuthResponse> Login(loginDto loginDto);
    }
}
