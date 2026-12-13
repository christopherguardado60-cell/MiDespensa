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
public class ListasController : ControllerBase
{
    private readonly AppDbContext _db;
    public ListasController(AppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    [HttpPost("hogares/{hogarId}/listas")]
    public async Task<IActionResult> Crear(int hogarId, CrearListaDto dto)
    {
        if (!await EsMiembro(hogarId)) return Forbid();

        var lista = new ListaCompra { HogarId = hogarId, GeneradaAutomatica = dto.Auto, Estado = "abierta" };
        _db.ListasCompras.Add(lista);
        await _db.SaveChangesAsync();

        if (dto.Auto)
        {
            var inventarioBajo = await _db.Inventarios.Include(i => i.Producto).Where(i => i.HogarId == hogarId && i.Cantidad <= i.Producto!.StockMinimo).ToListAsync();
            foreach (var inv in inventarioBajo)
            {
                _db.ItemsLista.Add(new ItemLista { ListaId = lista.Id, ProductoId = inv.ProductoId, Cantidad = Math.Max(1, inv.Producto!.StockMinimo - inv.Cantidad) });
            }
            await _db.SaveChangesAsync();
        }

        var items = await _db.ItemsLista.Include(i => i.Producto).Where(i => i.ListaId == lista.Id)
            .Select(i => new { i.Id, i.ProductoId, nombre = i.Producto!.Nombre, i.Cantidad, i.Comprado }).ToListAsync();

        return StatusCode(201, new { lista.Id, lista.Estado, lista.GeneradaAutomatica, items });
    }

    [HttpPost("listas/{id}/cerrar")]
    public async Task<IActionResult> Cerrar(int id)
    {
        var lista = await _db.ListasCompras.Include(l => l.Items).FirstOrDefaultAsync(l => l.Id == id);
        if (lista == null) return NotFound();
        if (!await EsMiembro(lista.HogarId)) return Forbid();
        if (lista.Estado == "cerrada") return UnprocessableEntity(new { error = new { code = "LISTA_CERRADA" } });

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            int actualizados = 0;
            foreach (var item in lista.Items.Where(i => i.Comprado))
            {
                var inv = await _db.Inventarios.FirstOrDefaultAsync(i => i.HogarId == lista.HogarId && i.ProductoId == item.ProductoId);
                if (inv == null)
                {
                    inv = new Inventario { HogarId = lista.HogarId, ProductoId = item.ProductoId, Cantidad = item.Cantidad };
                    _db.Inventarios.Add(inv);
                }
                else inv.Cantidad += item.Cantidad;

                _db.Movimientos.Add(new Movimiento { Inventario = inv, Tipo = "entrada", Cantidad = item.Cantidad, Motivo = $"Compra lista #{lista.Id}" });
                actualizados++;
            }
            lista.Estado = "cerrada"; lista.FechaCierre = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new { lista.Id, lista.Estado, lista.FechaCierre, itemsActualizados = actualizados, inventarioActualizado = true });
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    private async Task<bool> EsMiembro(int hogarId) => await _db.MiembrosHogar.AnyAsync(m => m.HogarId == hogarId && m.UsuarioId == UserId);
}