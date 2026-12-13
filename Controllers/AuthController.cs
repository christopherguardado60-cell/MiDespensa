using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiDespensa.Api.Data;
using MiDespensa.Api.Dtos;
using MiDespensa.Api.Models;
using MiDespensa.Api.Services;

namespace MiDespensa.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _token;

    public AuthController(AppDbContext db, TokenService token)
    {
        _db = db; _token = token;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
            return BadRequest(new { error = new { code = "EMAIL_INVALIDO", message = "Email inválido" } });

        if (await _db.Usuarios.AnyAsync(u => u.Email == dto.Email))
            return Conflict(new { error = new { code = "EMAIL_DUPLICADO", message = "El email ya está registrado" } });

        var u = new Usuario
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };
        _db.Usuarios.Add(u);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { u.Id, u.Nombre, u.Email, u.FechaRegistro });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var u = await _db.Usuarios.FirstOrDefaultAsync(x => x.Email == dto.Email);
        if (u == null || !BCrypt.Net.BCrypt.Verify(dto.Password, u.PasswordHash))
            return Unauthorized(new { error = new { code = "CREDENCIALES_INVALIDAS", message = "Email o contraseña incorrectos" } });

        return Ok(new
        {
            accessToken = _token.Generar(u),
            tokenType = "Bearer",
            expiresIn = 3600
        });
    }
}