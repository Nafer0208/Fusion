using Microsoft.EntityFrameworkCore;
using MypeChat.Api.Models;

namespace MypeChat.Api.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext>options) : base(options)
    {
        
    }

    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<DetalleCarrito> DetalleCarritos => Set<DetalleCarrito>();
    public DbSet<Cupon> Cupones => Set<Cupon>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallePedidos => Set<DetallePedido>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Conversacion> Conversaciones => Set<Conversacion>();
    public DbSet<Mensaje> Mensajes => Set<Mensaje>();
    public DbSet<SolicitarAsesor> SolicitudesAsesor => Set<SolicitarAsesor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Negocio>().ToTable("negocio");
            modelBuilder.Entity<Usuario>().ToTable("usuario");
            modelBuilder.Entity<Cliente>().ToTable("cliente");
            modelBuilder.Entity<Categoria>().ToTable("categoria");
            modelBuilder.Entity<Producto>().ToTable("producto");
            modelBuilder.Entity<Carrito>().ToTable("carrito");
            modelBuilder.Entity<DetalleCarrito>().ToTable("detalle_carrito");
            modelBuilder.Entity<Cupon>().ToTable("cupon");
            modelBuilder.Entity<Pedido>().ToTable("pedido");
            modelBuilder.Entity<DetallePedido>().ToTable("detalle_pedido");
            modelBuilder.Entity<Pago>().ToTable("pago");
            modelBuilder.Entity<Conversacion>().ToTable("conversacion");
            modelBuilder.Entity<Mensaje>().ToTable("mensaje");
            modelBuilder.Entity<SolicitarAsesor>().ToTable("solicitar_asesor");

        //Negocio - Usuario
        modelBuilder.Entity<Usuario>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(c => c.IdNegocio);

        //Negocio - Cliente
         modelBuilder.Entity<Cliente>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(c => c.IdNegocio);

        //Negocio - Categoria
         modelBuilder.Entity<Categoria>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(c => c.IdNegocio);

        //Negocio - Producto
         modelBuilder.Entity<Producto>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(p => p.IdNegocio);

        //Categoria - Producto
         modelBuilder.Entity<Producto>()
            .HasOne<Categoria>()
            .WithMany()
            .HasForeignKey(p => p.IdCategoria);

        //Cliente - Carrito
         modelBuilder.Entity<Carrito>()
            .HasOne<Cliente>()
            .WithOne()
            .HasForeignKey<Carrito>(c => c.IdCliente);

        //Carrito - DetalleCarrito
         modelBuilder.Entity<DetalleCarrito>()
            .HasOne<Carrito>()
            .WithMany()
            .HasForeignKey(d => d.IdCarrito);

        //Producto - DetalleCarrito
         modelBuilder.Entity<DetalleCarrito>()
            .HasOne<Producto>()
            .WithMany()
            .HasForeignKey(p => p.IdProducto);

        //Negocio - Cupon
         modelBuilder.Entity<Cupon>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(c => c.IdNegocio);

        //Negocio - Pedido
         modelBuilder.Entity<Pedido>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(p => p.IdNegocio);

        //Cliente - Pedido
         modelBuilder.Entity<Pedido>()
            .HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(p => p.IdCliente);

        //Cupon - Pedido
         modelBuilder.Entity<Pedido>()
            .HasOne<Cupon>()
            .WithMany()
            .HasForeignKey(p => p.IdCupon)
            .IsRequired(false);

        //Pedido - DetallePedido
        modelBuilder.Entity<DetallePedido>()
            .HasOne<Pedido>()
            .WithMany()
            .HasForeignKey(d => d.IdPedido);

        //Producto - DetallePedido
        modelBuilder.Entity<DetallePedido>()
            .HasOne<Producto>()
            .WithMany()
            .HasForeignKey(d => d.IdProducto);

        //Pedido - Pago
        modelBuilder.Entity<Pago>()
            .HasOne<Pedido>()
            .WithMany()
            .HasForeignKey(p => p.IdPedido);

        //Negocio - Conversacion
           modelBuilder.Entity<Conversacion>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(c => c.IdNegocio);

        //Cliente - Conversacion
           modelBuilder.Entity<Conversacion>()
            .HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(c => c.IdCliente);

        //Conversacion - Mensaje
           modelBuilder.Entity<Mensaje>()
            .HasOne<Conversacion>()
            .WithMany()
            .HasForeignKey(m => m.IdConversacion);

        //Negocio - SolicitarAsesor
           modelBuilder.Entity<SolicitarAsesor>()
            .HasOne<Negocio>()
            .WithMany()
            .HasForeignKey(s => s.IdNegocio);

        //Cliente - SolicitarAsesor
           modelBuilder.Entity<SolicitarAsesor>()
            .HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(s => s.IdCliente);

    }
    
}