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
[Route("api/v1")]
public class InventarioController : ControllerBase
{
    private readonly AppDbContext _db;
    public InventarioController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpGet("hogares/{hogarId}/inventario")]
    public async Task<IActionResult> Listar(int hogarId, [FromQuery] bool porVencer = false)
    {
        if (!await EsMiembro(hogarId)) return Forbid();

        var query = _db.Inventarios.Include(i => i.Producto).Where(i => i.HogarId == hogarId);

        if (porVencer)
        {
            var limite = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3));
            query = query.Where(i => i.FechaCaducidad != null && i.FechaCaducidad <= limite);
        }

        var data = await query.Select(i => new
        {
            i.Id, i.ProductoId, productoNombre = i.Producto!.Nombre,
            i.Cantidad, i.FechaCaducidad,
            alertaStockBajo = i.Cantidad <= i.Producto.StockMinimo,
            alertaVencimiento = i.FechaCaducidad != null && i.FechaCaducidad <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3))
        }).ToListAsync();

        return Ok(data);
    }

    [HttpPost("hogares/{hogarId}/inventario")]
    public async Task<IActionResult> Agregar(int hogarId, AgregarInventarioDto dto)
    {
        if (!await EsMiembro(hogarId)) return Forbid();

        if (dto.FechaCaducidad.HasValue && dto.FechaCaducidad < DateOnly.FromDateTime(DateTime.UtcNow))
            return BadRequest(new { error = new { code = "FECHA_INVALIDA", message = "La caducidad no puede ser pasada." } });

        if (await _db.Inventarios.AnyAsync(i => i.HogarId == hogarId && i.ProductoId == dto.ProductoId))
            return Conflict(new { error = new { code = "PRODUCTO_DUPLICADO" } });

        var inv = new Inventario { HogarId = hogarId, ProductoId = dto.ProductoId, Cantidad = dto.Cantidad, FechaCaducidad = dto.FechaCaducidad };
        _db.Inventarios.Add(inv);
        await _db.SaveChangesAsync();
        return StatusCode(201, inv);
    }

    [HttpPost("inventario/{id}/movimientos")]
    public async Task<IActionResult> Movimiento(int id, MovimientoDto dto)
    {
        var inv = await _db.Inventarios.Include(i => i.Producto).FirstOrDefaultAsync(i => i.Id == id);
        if (inv == null) return NotFound();
        if (!await EsMiembro(inv.HogarId)) return Forbid();

        if (dto.Tipo != "entrada" && dto.Tipo != "salida")
            return BadRequest(new { error = new { code = "TIPO_INVALIDO" } });

        if (dto.Tipo == "salida" && dto.Cantidad > inv.Cantidad)
            return UnprocessableEntity(new { error = new { code = "STOCK_NEGATIVO", message = "No se puede registrar una salida mayor al stock disponible.", details = new { stockActual = inv.Cantidad, solicitado = dto.Cantidad } } });

        inv.Cantidad += dto.Tipo == "entrada" ? dto.Cantidad : -dto.Cantidad;

        var mov = new Movimiento { InventarioId = id, Tipo = dto.Tipo, Cantidad = dto.Cantidad, Motivo = dto.Motivo };
        _db.Movimientos.Add(mov);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { mov.Id, mov.Tipo, mov.Cantidad, stockRestante = inv.Cantidad, mov.Fecha });
    }

    private async Task<bool> EsMiembro(int hogarId) => await _db.MiembrosHogar.AnyAsync(m => m.HogarId == hogarId && m.UsuarioId == UserId);
}