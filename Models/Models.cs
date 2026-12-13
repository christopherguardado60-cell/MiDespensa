namespace MiDespensa.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}

public class Hogar
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}

public class MiembroHogar
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public int HogarId { get; set; }
    public Hogar? Hogar { get; set; }
    public string Rol { get; set; } = "miembro"; // admin | miembro
}

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Icono { get; set; }
}

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
    public string UnidadMedida { get; set; } = "unidad";
    public int StockMinimo { get; set; } = 0;
}

public class Inventario
{
    public int Id { get; set; }
    public int HogarId { get; set; }
    public Hogar? Hogar { get; set; }
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public int Cantidad { get; set; } = 0;
    public DateOnly? FechaCaducidad { get; set; }
}

public class Movimiento
{
    public int Id { get; set; }
    public int InventarioId { get; set; }
    public Inventario? Inventario { get; set; }
    public string Tipo { get; set; } = "entrada"; // entrada | salida
    public int Cantidad { get; set; }
    public string? Motivo { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

public class ListaCompra
{
    public int Id { get; set; }
    public int HogarId { get; set; }
    public Hogar? Hogar { get; set; }
    public string Estado { get; set; } = "abierta"; // abierta | cerrada
    public bool GeneradaAutomatica { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaCierre { get; set; }
    public List<ItemLista> Items { get; set; } = new();
}

public class ItemLista
{
    public int Id { get; set; }
    public int ListaId { get; set; }
    public ListaCompra? Lista { get; set; }
    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public int Cantidad { get; set; } = 1;
    public bool Comprado { get; set; }
}