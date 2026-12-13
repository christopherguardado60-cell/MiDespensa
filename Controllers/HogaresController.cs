using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiDespensa.Api.Data;
using MiDespensa.Api.Dtos;
using MiDespensa.Api.Models;

namespace MiDespensa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/hogares")]
public class HogaresController : ControllerBase
{
    private readonly AppDbContext _db;
    public HogaresController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpPost]
    public async Task<IActionResult> Crear(CrearHogarDto dto)
    {
        var h = new Hogar { Nombre = dto.Nombre };
        _db.Hogares.Add(h);
        await _db.SaveChangesAsync();

        _db.MiembrosHogar.Add(new MiembroHogar { HogarId = h.Id, UsuarioId = UserId, Rol = "admin" });
        await _db.SaveChangesAsync();

        return StatusCode(201, new { h.Id, h.Nombre, rolUsuario = "admin", h.FechaCreacion });
    }

    [HttpGet]
    public async Task<IActionResult> MisHogares()
    {
        var data = await _db.MiembrosHogar
            .Where(m => m.UsuarioId == UserId)
            .Select(m => new { m.HogarId, m.Hogar!.Nombre, m.Rol })
            .ToListAsync();
        return Ok(data);
    }
}