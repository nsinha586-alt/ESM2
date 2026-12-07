using ESM.Application.DTOs;
using ESM.Application.Interfaces;
using ESM.Data.Identity;
using ESM.Data.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ESM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthController(IJwtTokenService jwtService, UserManager<ApplicationUser> userManager, IRefreshTokenService refreshTokenService)
    {
        _jwtService = jwtService;
        _userManager = userManager;
        _refreshTokenService = refreshTokenService;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        // Find user in SQL Server
        var user = await _userManager.FindByEmailAsync(request.Username);

        if (user == null)
            return Unauthorized("Invalid email or password.");

        // Verify password hash
        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user, request.Password);

        if (!isPasswordValid)
            return Unauthorized("Invalid email or password.");

        // Get user's roles
        var roles = await _userManager.GetRolesAsync(user);

        var role = roles.FirstOrDefault() ?? "Student";

        // Generate JWT
        var accessToken = _jwtService.GenerateToken(user.Email!, role);

        var refreshToken = await _refreshTokenService.GenerateAsync(user.Id);

        return Ok(new LoginResponseDto
        {
            Token = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        });
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
            return BadRequest("Email already registered.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(x => x.Description));

        await _userManager.AddToRoleAsync(user, "Student");

        return Ok("Registration successful.");
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(string refreshToken)
    {
        var result = await _refreshTokenService.RotateAsync(refreshToken);

        if (result == null)
            return Unauthorized("Invalid or expired refresh token.");

        var user = await _userManager.FindByIdAsync(result.Value.UserId);

        if (user == null)
            return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtService.GenerateToken(
            user.Email!,
            roles.FirstOrDefault() ?? "Student");

        return Ok(new LoginResponseDto
        {
            Token = accessToken,
            RefreshToken = result.Value.NewToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        });
    }
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(string refreshToken)
    {
        await _refreshTokenService.RevokeAsync(refreshToken);

        return Ok("Logged out successfully.");
    }
}