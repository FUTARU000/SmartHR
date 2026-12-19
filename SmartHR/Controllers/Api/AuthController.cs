using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHR.Data;
using SmartHR.DTOs;
using SmartHR.Models;
using SmartHR.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace SmartHR.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _tokenService;
    private readonly PasswordHasher<Administrateur> _passwordHasher = new();

    public AuthController(ApplicationDbContext context, IJwtTokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim();
        var admin = await _context.Set<Administrateur>()
            .SingleOrDefaultAsync(a => a.Email == email);

        if (admin == null || !admin.EstActif)
            return Unauthorized(new { message = "Invalid email or password." });

        // MotDePasseHash must contain a hash created by PasswordHasher<Administrateur>.
        var verification = _passwordHasher.VerifyHashedPassword(
            admin, admin.MotDePasseHash, request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password." });

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.MotDePasseHash = _passwordHasher.HashPassword(admin, request.Password);
            await _context.SaveChangesAsync();
        }

        admin.DerniereConnexion = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _tokenService.CreateToken(admin);
        var expiry = DateTime.UtcNow.AddMinutes(
            int.TryParse(HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Jwt:ExpiryMinutes"], out var m)
                ? m : 60);

        return Ok(new LoginResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expiry,
            IdAdministrateur = admin.IdAdministrateur,
            NomComplet = $"{admin.Prenom} {admin.Nom}",
            Email = admin.Email
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var idValue = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (!int.TryParse(idValue, out var id))
            return Unauthorized();

        var admin = await _context.Set<Administrateur>()
            .Where(a => a.IdAdministrateur == id)
            .Select(a => new { a.IdAdministrateur, a.Nom, a.Prenom, a.Email, a.EstActif })
            .SingleOrDefaultAsync();

        if (admin == null || !admin.EstActif)
            return Unauthorized();

        return Ok(admin);
    }
}