using Microsoft.AspNetCore.Identity;

namespace BackendLab1.Services
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(IdentityUser user);
    }
}
