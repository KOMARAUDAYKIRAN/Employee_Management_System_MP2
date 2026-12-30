using EMS.API.Data;
using EMS.API.DTOs;
using EMS.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EMS.API.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // REGISTER
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var exists = await _context.Users.AnyAsync(u => u.Username == dto.Username);

        if (exists)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Username already exists"
            };
        }

        var user = new AppUser
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Admin", CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.Employees.AddRange(Sample.Team(user.Workspace));
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Success = true,
            Message = "Registration successful"
        };
    }

    public async Task<AuthResponseDto> UpdateAsync(RegisterDto dto,string currentPassword)
    {
        var user=await _context.Users.SingleOrDefaultAsync(u=>u.Workspace==_context.Workspace);
        if(user==null || !BCrypt.Net.BCrypt.Verify(currentPassword,user.PasswordHash))
            return new AuthResponseDto{Message="Incorrect current password."};
        user.Username=dto.Username;
        user.PasswordHash=BCrypt.Net.BCrypt.HashPassword(dto.Password);
        await _context.SaveChangesAsync();
        return new AuthResponseDto{Success=true,Username=user.Username,Role=user.Role,Token=GenerateToken(user)};
    }

    // LOGIN
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Invalid credentials"
            };
        }

        var token = GenerateToken(user);

        return new AuthResponseDto
        {
            Success = true,
            Username = user.Username,
            Role = user.Role,
            Token = token
        };
    }

    public async Task<AuthResponseDto> Demo(bool viewer)
    {
        var user = new AppUser {Username="Guest",Role=viewer?"Viewer":"Admin",Workspace="demo-"+Guid.NewGuid().ToString("N")};
        var cutoff=DateTime.UtcNow.AddHours(-9);
        await _context.Employees.IgnoreQueryFilters().Where(e=>e.Workspace.StartsWith("demo-") && e.CreatedAt<cutoff).ExecuteDeleteAsync();
        _context.Employees.AddRange(Sample.Team(user.Workspace));
        await _context.SaveChangesAsync();
        return new AuthResponseDto{Success=true,Username=user.Username,Role=user.Role,Token=GenerateToken(user)};
    }
    // JWT TOKEN
    private string GenerateToken(AppUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("workspace",user.Workspace)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(
                double.Parse(_config["Jwt:ExpiryHours"] ?? "8")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
