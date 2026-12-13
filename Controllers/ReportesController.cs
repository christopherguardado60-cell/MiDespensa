using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiDespensa.Api.Data;

namespace MiDespensa.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/hogares/{hogarId}")]
public class ReportesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportesController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("alertas")]
    public async Task<IActionResult> Alertas(int hogarId)
    {
        if (!await EsMiembro(hogarId)) return Forbid();

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var limite = hoy.AddDays(3);

        var porVencer = await _db.Inventarios.Include(i => i.Producto)
            .Where(i => i.HogarId == hogarId && i.FechaCaducidad != null && i.FechaCaducidad <= limite)
            .Select(i => new { inventarioId = i.Id, producto = i.Producto!.Nombre, i.FechaCaducidad, diasRestantes = i.FechaCaducidad!.Value.DayNumber - hoy.DayNumber })
            .ToListAsync();

        var stockBajo = await _db.Inventarios.Include(i => i.Producto)
            .Where(i => i.HogarId == hogarId && i.Cantidad <= i.Producto!.StockMinimo)
            .Select(i => new { productoId = i.ProductoId, producto = i.Producto!.Nombre, cantidadActual = i.Cantidad, stockMinimo = i.Producto.StockMinimo })
            .ToListAsync();

        return Ok(new { porVencer, stockBajo });
    }

    private async Task<bool> EsMiembro(int hogarId) => await _db.MiembrosHogar.AnyAsync(m => m.HogarId == hogarId && m.UsuarioId == UserId);
}