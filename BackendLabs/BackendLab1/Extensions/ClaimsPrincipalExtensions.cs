using System.Security.Claims;

namespace BackendLab1.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Извлекает ID пользователя (строку) из Claims
        public static string GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? throw new UnauthorizedAccessException("User ID not found.");
        }
    }
}
