using Microsoft.EntityFrameworkCore;
using MiDespensa.Api.Models;

namespace MiDespensa.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Hogar> Hogares => Set<Hogar>();
    public DbSet<MiembroHogar> MiembrosHogar => Set<MiembroHogar>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();
    public DbSet<Movimiento> Movimientos => Set<Movimiento>();
    public DbSet<ListaCompra> ListasCompras => Set<ListaCompra>();
    public DbSet<ItemLista> ItemsLista => Set<ItemLista>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Mapeos exactos a las tablas que creaste en SSMS
        mb.Entity<Usuario>().ToTable("usuarios");
        mb.Entity<Usuario>().Property(x => x.Nombre).HasColumnName("nombre");
        mb.Entity<Usuario>().Property(x => x.Email).HasColumnName("email");
        mb.Entity<Usuario>().Property(x => x.PasswordHash).HasColumnName("password_hash");
        mb.Entity<Usuario>().Property(x => x.FechaRegistro).HasColumnName("fecha_registro");

        mb.Entity<Hogar>().ToTable("hogares");
        mb.Entity<Hogar>().Property(x => x.Nombre).HasColumnName("nombre");
        mb.Entity<Hogar>().Property(x => x.FechaCreacion).HasColumnName("fecha_creacion");

        mb.Entity<MiembroHogar>().ToTable("miembros_hogar");
        mb.Entity<MiembroHogar>().Property(x => x.UsuarioId).HasColumnName("usuario_id");
        mb.Entity<MiembroHogar>().Property(x => x.HogarId).HasColumnName("hogar_id");
        mb.Entity<MiembroHogar>().Property(x => x.Rol).HasColumnName("rol");
        mb.Entity<MiembroHogar>().HasIndex(x => new { x.UsuarioId, x.HogarId }).IsUnique();

        mb.Entity<Categoria>().ToTable("categorias");
        mb.Entity<Categoria>().Property(x => x.Nombre).HasColumnName("nombre");
        mb.Entity<Categoria>().Property(x => x.Icono).HasColumnName("icono");

        mb.Entity<Producto>().ToTable("productos");
        mb.Entity<Producto>().Property(x => x.Nombre).HasColumnName("nombre");
        mb.Entity<Producto>().Property(x => x.CategoriaId).HasColumnName("categoria_id");
        mb.Entity<Producto>().Property(x => x.UnidadMedida).HasColumnName("unidad_medida");
        mb.Entity<Producto>().Property(x => x.StockMinimo).HasColumnName("stock_minimo");

        mb.Entity<Inventario>().ToTable("inventario");
        mb.Entity<Inventario>().Property(x => x.HogarId).HasColumnName("hogar_id");
        mb.Entity<Inventario>().Property(x => x.ProductoId).HasColumnName("producto_id");
        mb.Entity<Inventario>().Property(x => x.Cantidad).HasColumnName("cantidad");
        mb.Entity<Inventario>().Property(x => x.FechaCaducidad).HasColumnName("fecha_caducidad");
        mb.Entity<Inventario>().HasIndex(x => new { x.HogarId, x.ProductoId }).IsUnique();

        mb.Entity<Movimiento>().ToTable("movimientos");
        mb.Entity<Movimiento>().Property(x => x.InventarioId).HasColumnName("inventario_id");
        mb.Entity<Movimiento>().Property(x => x.Tipo).HasColumnName("tipo");
        mb.Entity<Movimiento>().Property(x => x.Cantidad).HasColumnName("cantidad");
        mb.Entity<Movimiento>().Property(x => x.Motivo).HasColumnName("motivo");
        mb.Entity<Movimiento>().Property(x => x.Fecha).HasColumnName("fecha");

        mb.Entity<ListaCompra>().ToTable("listas_compras");
        mb.Entity<ListaCompra>().Property(x => x.HogarId).HasColumnName("hogar_id");
        mb.Entity<ListaCompra>().Property(x => x.Estado).HasColumnName("estado");
        mb.Entity<ListaCompra>().Property(x => x.GeneradaAutomatica).HasColumnName("generada_automatica");
        mb.Entity<ListaCompra>().Property(x => x.FechaCreacion).HasColumnName("fecha_creacion");
        mb.Entity<ListaCompra>().Property(x => x.FechaCierre).HasColumnName("fecha_cierre");

        mb.Entity<ItemLista>().ToTable("items_lista");
        mb.Entity<ItemLista>().Property(x => x.ListaId).HasColumnName("lista_id");
        mb.Entity<ItemLista>().Property(x => x.ProductoId).HasColumnName("producto_id");
        mb.Entity<ItemLista>().Property(x => x.Cantidad).HasColumnName("cantidad");
        mb.Entity<ItemLista>().Property(x => x.Comprado).HasColumnName("comprado");
        mb.Entity<ItemLista>().HasIndex(x => new { x.ListaId, x.ProductoId }).IsUnique();
    }
}