namespace ESM.Application.Interfaces;

public interface IRefreshTokenService
{
    Task<string> GenerateAsync(string userId);

    Task<(string UserId, string NewToken)?> RotateAsync(string token);

    Task RevokeAsync(string token);
}