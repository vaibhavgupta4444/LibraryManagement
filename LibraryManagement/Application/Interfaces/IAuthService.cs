using LibraryManagement.ViewModels;

namespace LibraryManagement.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginViewModel loginModel);
    Task<AuthResponse> RegisterAsync(RegisterViewModel registerModel);
    Task<bool> UserExistsAsync(string email);
    string GenerateJwtToken(Guid userId, string email, string role);
}