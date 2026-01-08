using TodoAPITest.DTOs;  // FIXED
using TodoAPITest.Entities;
using TodoAPITest.Model; // FIXED

namespace TodoAPITest.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request);
    }
}