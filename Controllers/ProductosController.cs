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
public class ProductosController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductosController(AppDbContext db) => _db = db;

    [HttpGet("categorias")]
    public async Task<IActionResult> Categorias() => Ok(await _db.Categorias.ToListAsync());

    [HttpGet("productos")]
    public async Task<IActionResult> Listar([FromQuery] int? categoriaId, [FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var query = _db.Productos.AsQueryable();
        if (categoriaId.HasValue) query = query.Where(p => p.CategoriaId == categoriaId);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => EF.Functions.Like(p.Nombre, $"%{q}%")); // Adaptado para SQL Server

        var total = await query.CountAsync();
        var data = await query
            .OrderBy(p => p.Nombre)
            .Skip((page - 1) * limit).Take(limit)
            .Select(p => new { p.Id, p.Nombre, p.CategoriaId, p.UnidadMedida, p.StockMinimo })
            .ToListAsync();

        return Ok(new { data, meta = new { page, limit, total, totalPages = (int)Math.Ceiling(total / (double)limit) } });
    }

    [HttpPost("productos")]
    public async Task<IActionResult> Crear(CrearProductoDto dto)
    {
        var p = new Producto { Nombre = dto.Nombre, CategoriaId = dto.CategoriaId, UnidadMedida = dto.UnidadMedida, StockMinimo = dto.StockMinimo };
        _db.Productos.Add(p);
        await _db.SaveChangesAsync();
        return StatusCode(201, p);
    }
}