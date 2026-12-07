using ESM.Application.Interfaces;
using ESM.Data.Identity;
using ESM.Data.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ESM.Data.Security;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateAsync(string userId)
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(randomBytes);

        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return token;
    }

    public async Task<string?> ValidateAsync(string token)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token);

        if (storedToken == null ||
            storedToken.IsRevoked ||
            storedToken.IsUsed ||
            storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return null;
        }

        return storedToken.UserId;
    }

    public async Task<(string UserId, string NewToken)?> RotateAsync(
    string token)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token);

        if (storedToken == null ||
            storedToken.IsRevoked ||
            storedToken.IsUsed ||
            storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return null;
        }

        storedToken.IsUsed = true;
        storedToken.IsRevoked = true;

        var newToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var refreshToken = new RefreshToken
        {
            UserId = storedToken.UserId,
            Token = newToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync();

        return (storedToken.UserId, newToken);
    }

    public async Task RevokeAsync(string token)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token);

        if (storedToken != null)
        {
            storedToken.IsRevoked = true;
            await _context.SaveChangesAsync();
        }
    }
}