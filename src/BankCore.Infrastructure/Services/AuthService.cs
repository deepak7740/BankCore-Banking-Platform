using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BankCore.Application.DTOs.Auth;
using BankCore.Application.Interfaces;
using BankCore.Infrastructure.Data;
using BankCore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BankCore.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly BankCoreDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        BankCoreDbContext context,
        RoleManager<IdentityRole<Guid>> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Passwords do not match.");

        var customer = await _context.Customers
            .FirstOrDefaultAsync(x =>
                x.CustomerNumber == request.CustomerNumber);

        if (customer == null)
            throw new InvalidOperationException("Customer not found.");

        if (!string.Equals(
                customer.Email,
                request.Email,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Email does not match the registered customer email.");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
            throw new InvalidOperationException(
                "Email is already registered.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            CustomerId = customer.Id
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            throw new ArgumentException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        // Create Customer role if it doesn't exist
        if (!await _roleManager.RoleExistsAsync("Customer"))
        {
            var createRoleResult = await _roleManager.CreateAsync(
                new IdentityRole<Guid>("Customer"));

            if (!createRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(
                    "Unable to create Customer role: " +
                    string.Join(", ", createRoleResult.Errors.Select(e => e.Description)));
            }
        }

        // Assign Customer role to the new user
        var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                "Unable to assign Customer role.");
        }
        return await GenerateTokenAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!isPasswordValid)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        return await GenerateTokenAsync(user);
    }

    private async Task<AuthResponse> GenerateTokenAsync(
        ApplicationUser user)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT Key is missing.");

        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

        if (user.CustomerId.HasValue)
        {
            claims.Add(new Claim(
                "CustomerId",
                user.CustomerId.Value.ToString()));
        }

        claims.AddRange(roles.Select(role =>
            new Claim(ClaimTypes.Role, role)));

        var expiresAt = DateTime.UtcNow.AddMinutes(
            _configuration.GetValue<int>("Jwt:ExpiryMinutes", 30));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAt,
            Email = user.Email!,
            Role = string.Join(",", roles)
        };
    }
}