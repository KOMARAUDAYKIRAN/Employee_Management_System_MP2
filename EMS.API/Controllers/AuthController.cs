using EMS.API.DTOs;
using EMS.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("auth")]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("demo")]
    public Task<AuthResponseDto> Demo([FromQuery] bool viewer=false) => _authService.Demo(viewer);

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        dto.Username=dto.Username.Trim().ToLowerInvariant();
        if(!System.Text.RegularExpressions.Regex.IsMatch(dto.Username,@"^[a-z0-9_.-]{3,40}$") ||
            dto.Password.Length<10 || System.Text.Encoding.UTF8.GetByteCount(dto.Password)>72 ||
            !dto.Password.Any(char.IsLetter)|| !dto.Password.Any(char.IsDigit)||!dto.Password.Any(c=>!char.IsLetterOrDigit(c)))
            return BadRequest(new {message="Check username and password requirements."});
        AuthResponseDto result;
        try {result=await _authService.RegisterAsync(dto);}
        catch(Microsoft.EntityFrameworkCore.DbUpdateException){return Conflict(new{message="Username unavailable."});}

        if (!result.Success)
            return Conflict(result);

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        dto.Username=dto.Username.Trim().ToLowerInvariant();
        var result = await _authService.LoginAsync(dto);

        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }
}
