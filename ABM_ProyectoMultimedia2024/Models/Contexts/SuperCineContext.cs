using System;
using System.Collections.Generic;
using ABM_ProyectoMultimedia2024.Models.Tables;
using Microsoft.EntityFrameworkCore;

namespace ABM_ProyectoMultimedia2024.Models.Contexts;

public partial class SuperCineContext : DbContext
{
    public SuperCineContext()
    {
    }

    public SuperCineContext(DbContextOptions<SuperCineContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actor> Actor { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<DetalleActor> DetalleActor { get; set; }

    public virtual DbSet<DetalleDireccion> DetalleDireccion { get; set; }

    public virtual DbSet<DetalleDirector> DetalleDirector { get; set; }

    public virtual DbSet<DetalleGenero> DetalleGenero { get; set; }

    public virtual DbSet<DetallePedido> DetallePedido { get; set; }

    public virtual DbSet<Direccion> Direccion { get; set; }

    public virtual DbSet<Director> Director { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<Pelicula> Pelicula { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetalleActor>(entity =>
        {
            entity.HasKey(e => e.IdDetalleActor).HasName("PK_Pelicula_Actor");

            entity.HasOne(d => d.IdActorNavigation).WithMany(p => p.DetalleActor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Actor_Actor");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.DetalleActor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Actor_Pelicula");
        });

        modelBuilder.Entity<DetalleDireccion>(entity =>
        {
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.DetalleDireccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Direccion_Cliente");

            entity.HasOne(d => d.IdDireccionNavigation).WithMany(p => p.DetalleDireccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Direccion_Direccion");
        });

        modelBuilder.Entity<DetalleDirector>(entity =>
        {
            entity.HasOne(d => d.IdDirectorNavigation).WithMany(p => p.DetalleDirector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Director_Director");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.DetalleDirector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Director_Pelicula");
        });

        modelBuilder.Entity<DetalleGenero>(entity =>
        {
            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.DetalleGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_genero_Genero");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.DetalleGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_genero_Pelicula");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.DetallePedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Pedido_Pedido");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.DetallePedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detalle_Pedido_Pelicula");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Pedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Cliente");
        });

        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.IdPelicula).HasName("PK_Película");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
