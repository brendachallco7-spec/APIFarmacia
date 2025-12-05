using APIFarmacia.Models;
using Microsoft.EntityFrameworkCore;

namespace APIFarmacia.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Laboratorio> Laboratorios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Presentacion> Presentaciones { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Medicamento> Medicamentos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Detalle_Compra> DetallesCompra { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Detalle_Venta> DetallesVenta { get; set; }
        public DbSet<Metodo_Pago> MetodosPago { get; set; }
        public DbSet<Tipo_Alerta> Tipo_Alertas { get; set; }
        public DbSet<Alerta> Alertas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------
            // ROL
            // -------------------
            modelBuilder.Entity<Rol>()
                .ToTable("Rol")
                .HasKey(x => x.Id);

            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Nombre)
                .IsUnique();

            // -------------------
            // PERSONA
            // -------------------
            modelBuilder.Entity<Persona>()
                .ToTable("Persona")
                .HasOne(p => p.Rol)
                .WithMany(r => r.Personas)
                .HasForeignKey(p => p.Rol_Id);

            modelBuilder.Entity<Persona>()
                .HasIndex(p => p.Ci)
                .IsUnique();

            modelBuilder.Entity<Persona>()
                .HasIndex(p => p.Correo)
                .IsUnique();

            // -------------------
            // LABORATORIO / CATALOGO SIMPLE
            // -------------------
            modelBuilder.Entity<Laboratorio>()
                .ToTable("Laboratorio");

            modelBuilder.Entity<Categoria>()
                .ToTable("Categoria");

            modelBuilder.Entity<Presentacion>()
                .ToTable("Presentacion");

            modelBuilder.Entity<Proveedor>()
                .ToTable("Proveedor");

            modelBuilder.Entity<Proveedor>()
                .HasIndex(p => p.Nit)
                .IsUnique();

            // -------------------
            // MEDICAMENTO
            // -------------------
            modelBuilder.Entity<Medicamento>()
                .ToTable("Medicamento")
                .HasOne(m => m.Laboratorio)
                .WithMany(l => l.Medicamentos)
                .HasForeignKey(m => m.Laboratorio_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Medicamento>()
                .HasOne(m => m.Categoria)
                .WithMany(c => c.Medicamentos)
                .HasForeignKey(m => m.Categoria_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Medicamento>()
                .HasOne(m => m.Presentacion)
                .WithMany(p => p.Medicamentos)
                .HasForeignKey(m => m.Presentacion_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Medicamento>()
                .Property(m => m.Precio_Lista)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Medicamento>()
                .HasIndex(m => m.Codigo_Barras)
                .IsUnique();

            // -------------------
            // COMPRA Y DETALLE_COMPRA
            // -------------------
            modelBuilder.Entity<Compra>()
                .ToTable("Compra")
                .HasOne(c => c.Proveedor)
                .WithMany(p => p.Compras)
                .HasForeignKey(c => c.Proveedor_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Usuario = Persona que registra la compra
            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Usuario)
                .WithMany(p => p.ComprasRegistradas)
                .HasForeignKey(c => c.Usuario_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Compra>()
                .Property(c => c.Total_Compra)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Compra>()
                .ToTable("Detalle_Compra")
                .HasOne(d => d.Compra)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.Compra_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Compra>()
                .HasOne(d => d.Medicamento)
                .WithMany(m => m.Detalles_Compra)
                .HasForeignKey(d => d.Medicamento_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Compra>()
                .Property(d => d.Costo_Unitario)
                .HasPrecision(18, 2);

            // -------------------
            // VENTA Y DETALLE_VENTA
            // -------------------
            modelBuilder.Entity<Metodo_Pago>()
                .ToTable("Metodo_Pago");

            modelBuilder.Entity<Venta>()
                .ToTable("Venta")
                .HasOne(v => v.Usuario)
                .WithMany(p => p.VentasComoVendedor)
                .HasForeignKey(v => v.Usuario_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(p => p.VentasComoCliente)
                .HasForeignKey(v => v.Cliente_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Metodo_Pago)
                .WithMany(m => m.Ventas)
                .HasForeignKey(v => v.Metodo_Pago_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Total_Venta)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Venta>()
                .ToTable("Detalle_Venta")
                .HasOne(d => d.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(d => d.Venta_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Venta>()
                .HasOne(d => d.Medicamento)
                .WithMany(m => m.Detalles_Venta)
                .HasForeignKey(d => d.Medicamento_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Venta>()
                .Property(d => d.Precio_Unitario)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Venta>()
                .Property(d => d.Subtotal)
                .HasPrecision(18, 2);

            // -------------------
            // ALERTAS
            // -------------------
            modelBuilder.Entity<Tipo_Alerta>()
                .ToTable("Tipo_Alerta");

            modelBuilder.Entity<Alerta>()
                .ToTable("Alerta");
        }
    }
}
