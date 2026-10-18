using FlotaVehicular.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlotaVehicular.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CategoriaActivo> CategoriaActivo { get; set; }
    public DbSet<Vehiculo> Vehiculo { get; set; }
    public DbSet<Tecnico> Tecnico { get; set; }
    public DbSet<Especialidad> Especialidad { get; set; }
    public DbSet<TecnicoEspecialidad> TecnicoEspecialidad { get; set; }
    public DbSet<Repuesto> Repuesto { get; set; }
    public DbSet<Proveedor> Proveedor { get; set; }
    public DbSet<RepuestoProveedor> RepuestoProveedor { get; set; }
    public DbSet<OrdenMantenimiento> OrdenMantenimiento { get; set; }
    public DbSet<DetalleRepuesto> DetalleRepuesto { get; set; }
    public DbSet<AsignacionTecnico> AsignacionTecnico { get; set; }
    public DbSet<HistorialEstadoOrden> HistorialEstadoOrden { get; set; }
    public DbSet<HistorialEstadoActivo> HistorialEstadoActivo { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasSequence<int>("CategoriaActivoIds");
        modelBuilder.HasSequence<int>("VehiculoIds");
        modelBuilder.HasSequence<int>("TecnicoIds");
        modelBuilder.HasSequence<int>("EspecialidadIds");

        // CategoriaActivo
        modelBuilder.Entity<CategoriaActivo>(entity =>
        {
            entity.HasKey(e => e.IdCategoria);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdCategoria)
                .HasDefaultValueSql("NEXT VALUE FOR [CategoriaActivoIds]");
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
        });

        // Vehiculo
        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.IdVehiculo);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.HasIndex(e => e.Placa).IsUnique();
            entity.Property(e => e.IdVehiculo).HasDefaultValueSql("NEXT VALUE FOR [VehiculoIds]");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.RowVersion).IsRowVersion();
            entity.Property(e => e.Codigo).HasMaxLength(20);
            entity.Property(e => e.Placa).HasMaxLength(10);
            entity.Property(e => e.Marca).HasMaxLength(50);
            entity.Property(e => e.Modelo).HasMaxLength(50);
            entity.Property(e => e.Criticidad).HasMaxLength(20);
            entity.Property(e => e.Estado).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.FechaAdquisicion).HasColumnType("date");
            entity.Property(e => e.ValorReferencia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Imagen).HasMaxLength(100);

            entity.HasOne(d => d.Categoria)
                .WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tecnico
        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.IdTecnico);
            entity.HasIndex(e => e.Identificacion).IsUnique();
            entity.Property(e => e.IdTecnico).HasDefaultValueSql("NEXT VALUE FOR [TecnicoIds]");
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.Identificacion).HasMaxLength(20);
            entity.Property(e => e.Contacto).HasMaxLength(100);
            entity.Property(e => e.TarifaPorHora).HasColumnType("decimal(18, 2)");
        });

        // Especialidad
        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad);
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.Property(e => e.IdEspecialidad).HasDefaultValueSql("NEXT VALUE FOR [EspecialidadIds]");
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
        });

        // TecnicoEspecialidad (N:N con atributos propios)
        modelBuilder.Entity<TecnicoEspecialidad>(entity =>
        {
            entity.HasKey(e => new { e.IdTecnico, e.IdEspecialidad });
            entity.Property(e => e.NivelCertificacion).HasMaxLength(30);
            entity.Property(e => e.FechaDesde).HasColumnType("date");

            entity.HasOne(d => d.Tecnico)
                .WithMany(p => p.TecnicoEspecialidades)
                .HasForeignKey(d => d.IdTecnico)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Especialidad)
                .WithMany(p => p.TecnicoEspecialidades)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Repuesto
        modelBuilder.Entity<Repuesto>(entity =>
        {
            entity.HasKey(e => e.IdRepuesto);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.Property(e => e.IdRepuesto).ValueGeneratedNever();
            entity.Property(e => e.Codigo).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.UnidadMedida).HasMaxLength(20);
        });

        // Proveedor
        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor);
            entity.Property(e => e.IdProveedor).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Contacto).HasMaxLength(100);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.CondicionesGenerales).HasMaxLength(250);
        });

        // RepuestoProveedor (N:N con atributos propios)
        modelBuilder.Entity<RepuestoProveedor>(entity =>
        {
            entity.HasKey(e => new { e.IdRepuesto, e.IdProveedor });
            entity.Property(e => e.PrecioOfrecido).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Repuesto)
                .WithMany(p => p.RepuestoProveedores)
                .HasForeignKey(d => d.IdRepuesto)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Proveedor)
                .WithMany(p => p.RepuestoProveedores)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OrdenMantenimiento
        modelBuilder.Entity<OrdenMantenimiento>(entity =>
        {
            entity.HasKey(e => e.IdOrden);
            entity.HasIndex(e => e.NumeroOrden).IsUnique();
            entity.Property(e => e.IdOrden).ValueGeneratedNever();
            entity.Property(e => e.NumeroOrden).HasMaxLength(20);
            entity.Property(e => e.TipoMantenimiento).HasMaxLength(30);
            entity.Property(e => e.Prioridad).HasMaxLength(20);
            entity.Property(e => e.EstadoActual).HasMaxLength(30);
            entity.Property(e => e.Motivo).HasMaxLength(250);
            entity.Property(e => e.CostoTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FechaSolicitud).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Vehiculo)
                .WithMany(p => p.Ordenes)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // DetalleRepuesto (N:N con atributos propios)
        modelBuilder.Entity<DetalleRepuesto>(entity =>
        {
            entity.HasKey(e => new { e.IdOrden, e.IdRepuesto });
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Orden)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.IdOrden)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Repuesto)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.IdRepuesto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AsignacionTecnico
        modelBuilder.Entity<AsignacionTecnico>(entity =>
        {
            entity.HasKey(e => e.IdAsignacion);
            entity.Property(e => e.IdAsignacion).ValueGeneratedNever();
            entity.Property(e => e.HorasTrabajadas).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Orden)
                .WithMany(p => p.Asignaciones)
                .HasForeignKey(d => d.IdOrden)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Tecnico)
                .WithMany(p => p.Asignaciones)
                .HasForeignKey(d => d.IdTecnico)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // HistorialEstadoOrden
        modelBuilder.Entity<HistorialEstadoOrden>(entity =>
        {
            entity.HasKey(e => e.IdHistorial);
            entity.Property(e => e.IdHistorial).ValueGeneratedNever();
            entity.Property(e => e.EstadoAnterior).HasMaxLength(30);
            entity.Property(e => e.EstadoNuevo).HasMaxLength(30);
            entity.Property(e => e.UsuarioResponsable).HasMaxLength(80);
            entity.Property(e => e.Observacion).HasMaxLength(250);
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Orden)
                .WithMany(p => p.HistorialEstados)
                .HasForeignKey(d => d.IdOrden)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // HistorialEstadoActivo
        modelBuilder.Entity<HistorialEstadoActivo>(entity =>
        {
            entity.HasKey(e => e.IdHistorial);
            entity.Property(e => e.IdHistorial).ValueGeneratedNever();
            entity.Property(e => e.EstadoAnterior).HasMaxLength(30);
            entity.Property(e => e.EstadoNuevo).HasMaxLength(30);
            entity.Property(e => e.UsuarioResponsable).HasMaxLength(80);
            entity.Property(e => e.Observacion).HasMaxLength(250);
            entity.Property(e => e.FechaCambio).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Vehiculo)
                .WithMany(p => p.HistorialEstados)
                .HasForeignKey(d => d.IdVehiculo)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
