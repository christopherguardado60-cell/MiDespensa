namespace MiDespensa.Api.Dtos;

public record RegisterDto(string Nombre, string Email, string Password);
public record LoginDto(string Email, string Password);
public record CrearHogarDto(string Nombre);
public record InvitarMiembroDto(string Email, string Rol);
public record CrearProductoDto(string Nombre, int CategoriaId, string UnidadMedida, int StockMinimo);
public record AgregarInventarioDto(int ProductoId, int Cantidad, DateOnly? FechaCaducidad);
public record MovimientoDto(string Tipo, int Cantidad, string? Motivo);
public record CrearListaDto(bool Auto);
public record AgregarItemDto(int ProductoId, int Cantidad);
public record ActualizarItemDto(int? Cantidad, bool? Comprado);