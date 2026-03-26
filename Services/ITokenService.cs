using AuthService.API.Models;

namespace AuthService.API.Services;

public interface ITokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
}