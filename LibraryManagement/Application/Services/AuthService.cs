using LibraryManagement.Application.Interfaces;
using LibraryManagement.Infrastructure.Data;
using LibraryManagement.Models;
using LibraryManagement.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace LibraryManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IAuditServices _auditService;

    public AuthService(AppDbContext context, IConfiguration configuration, IAuditServices auditService)
    {
        _context = context;
        _configuration = configuration;
        _auditService = auditService;
    }

    public async Task<AuthResponse> LoginAsync(LoginViewModel loginModel)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == loginModel.Email.ToLower());

            if (user == null)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            if (string.IsNullOrEmpty(user.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword("password123");
                await _context.SaveChangesAsync();
            }

            if (!BCrypt.Net.BCrypt.Verify(loginModel.Password, user.Password))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            var token = GenerateJwtToken(user.Id, user.Email, user.Role.ToString());

            return new AuthResponse
            {
                Success = true,
                Message = "Login successful",
                Token = token,
                Role = user.Role.ToString(),
                UserId = user.Id,
                UserName = user.Name
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse
            {
                Success = false,
                Message = $"An error occurred during login: {ex.Message}"
            };
        }
    }

    public async Task<AuthResponse> RegisterAsync(RegisterViewModel registerModel)
    {
        try
        {
            if (await UserExistsAsync(registerModel.Email))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "User with this email already exists"
                };
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerModel.Password);

            var user = new User
            {
                Name = registerModel.Name,
                Email = registerModel.Email,
                Password = hashedPassword,
                Role = registerModel.IsAdmin ? Domain.Enums.Role.Admin : Domain.Enums.Role.Student
            };
            _auditService.SetCreateAuditFields(user);
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user.Id, user.Email, user.Role.ToString());

            return new AuthResponse
            {
                Success = true,
                Message = "Registration successful",
                Token = token,
                Role = user.Role.ToString(),
                UserId = user.Id,
                UserName = user.Name
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse
            {
                Success = false,
                Message = $"An error occurred during registration: {ex.Message}"
            };
        }
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public string GenerateJwtToken(Guid userId, string email, string role)
    {
        var jwtKey = _configuration.GetSection("JwtSettings:SecretKey").Value ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
        var key = Encoding.ASCII.GetBytes(jwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}