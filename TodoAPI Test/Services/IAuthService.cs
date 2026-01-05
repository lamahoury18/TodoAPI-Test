using TodoAPI_Test.DTOs;  // FIXED
using TodoAPI_Test.Entities;
using TodoAPI_Test.Model; // FIXED

namespace TodoAPI_Test.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request);
    }
}