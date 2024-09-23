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

    public virtual DbSet<DetalleDirector> DetalleDirector { get; set; }

    public virtual DbSet<DetalleGenero> DetalleGenero { get; set; }

    public virtual DbSet<DetallePedido> DetallePedido { get; set; }

    public virtual DbSet<Director> Director { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<Pelicula> Pelicula { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= ANDRE; Database=SuperCine;TrustServerCertificate=True;Trusted_Connection=True;");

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
