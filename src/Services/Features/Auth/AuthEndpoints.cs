using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Services.Features.Auth.Models;
using Services.Persistence;
using Shared.Endpoints;

namespace Services.Features.Auth;

public sealed class AuthEndpoints : IEndpointDefinition
{
    public sealed record RegisterRequest(string Username, string Password, string BootstrapKey);
    public sealed record LoginRequest(string Username, string Password);
    public sealed record TokenResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAt);
    public sealed record UserResponse(Guid Id, string Username);

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/register", Register).AllowAnonymous().RequireRateLimiting("auth");
        app.MapPost("/api/auth/login", Login).AllowAnonymous().RequireRateLimiting("auth");
        app.MapGet("/api/auth/me", Me);
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        AppDbContext db,
        IPasswordHasher<AppUser> passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var configuredBootstrapKey = configuration["Auth:BootstrapKey"];
        if (string.IsNullOrEmpty(configuredBootstrapKey) || string.IsNullOrEmpty(request.BootstrapKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(configuredBootstrapKey), Encoding.UTF8.GetBytes(request.BootstrapKey)))
            return Results.Unauthorized();

        var username = request.Username?.Trim();
        if (string.IsNullOrWhiteSpace(username) || username.Length is < 3 or > 64)
            return Results.BadRequest("O usuário deve ter entre 3 e 64 caracteres.");
        if (username.Any(char.IsControl))
            return Results.BadRequest("O usuário contém caracteres inválidos.");
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 12 || request.Password.Length > 128)
            return Results.BadRequest("A senha deve ter entre 12 e 128 caracteres.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(4193812)", cancellationToken);
        if (await db.Users.AnyAsync(cancellationToken))
            return Results.Conflict("O cadastro inicial já foi concluído.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Username = username,
            NormalizedUsername = username.ToUpperInvariant(),
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Results.Created("/api/auth/me", new UserResponse(user.Id, user.Username));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        AppDbContext db,
        IPasswordHasher<AppUser> passwordHasher,
        AuthTokenService tokenService,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = request.Username?.Trim().ToUpperInvariant();
        var user = string.IsNullOrEmpty(normalizedUsername)
            ? null
            : await db.Users.SingleOrDefaultAsync(u => u.NormalizedUsername == normalizedUsername, cancellationToken);
        if (user is null || string.IsNullOrEmpty(request.Password) ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Results.Unauthorized();

        var (token, expiresAt) = tokenService.CreateToken(user);
        return Results.Ok(new TokenResponse(token, "Bearer", expiresAt));
    }

    private static async Task<IResult> Me(ClaimsPrincipal principal, AppDbContext db, CancellationToken cancellationToken)
    {
        var subject = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue("sub");
        if (!Guid.TryParse(subject, out var userId)) return Results.Unauthorized();
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
        return user is null ? Results.Unauthorized() : Results.Ok(new UserResponse(user.Id, user.Username));
    }
}
