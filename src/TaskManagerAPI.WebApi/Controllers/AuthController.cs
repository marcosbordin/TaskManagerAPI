using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagerAPI.Infrastructure.Data;
using TaskManagerAPI.WebApi.Configuration;
using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _db;

    public AuthController(IConfiguration configuration, AppDbContext db)
    {
        _configuration = configuration;
        _db = db;
    }

    [HttpPost("registro")]
    [ProducesResponseType(typeof(RegistroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registro([FromBody] RegistroRequest request, CancellationToken cancellationToken)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        if (await _db.Admins.AnyAsync(a => a.Email == emailNormalizado, cancellationToken))
            return BadRequest(new { message = "Já existe um admin com este e-mail." });

        var admin = new Admin
        {
            Email = emailNormalizado,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha),
            Nome = request.Nome.Trim()
        };
        _db.Admins.Add(admin);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(Registro), new { id = admin.Id }, new RegistroResponse(admin.Id, admin.Email, admin.Nome));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var emailNormalizado = request.Email?.Trim().ToLowerInvariant();
        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Email == emailNormalizado, cancellationToken);
        if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Senha, admin.SenhaHash))
            return Unauthorized(new { message = "E-mail ou senha inválidos." });

        var jwt = _configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>();
        if (string.IsNullOrEmpty(jwt?.Key)) return StatusCode(500, "JWT não configurado.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.Email, admin.Email),
            new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new Claim(ClaimTypes.Name, admin.Nome)
        };
        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(jwt.ExpirationHours),
            signingCredentials: creds);
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new LoginResponse(tokenString));
    }
}

public record LoginRequest(
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "O e-mail é obrigatório.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "E-mail inválido.")]
    string Email,
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "A senha é obrigatória.")]
    string Senha);

public record LoginResponse(string Token);

public record RegistroRequest(
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "O e-mail é obrigatório.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "E-mail inválido.")]
    [System.ComponentModel.DataAnnotations.MaxLength(256)]
    string Email,
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "A senha é obrigatória.")]
    [System.ComponentModel.DataAnnotations.MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    string Senha,
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "O nome é obrigatório.")]
    [System.ComponentModel.DataAnnotations.MinLength(1)]
    [System.ComponentModel.DataAnnotations.MaxLength(200)]
    string Nome);

public record RegistroResponse(int Id, string Email, string Nome);
