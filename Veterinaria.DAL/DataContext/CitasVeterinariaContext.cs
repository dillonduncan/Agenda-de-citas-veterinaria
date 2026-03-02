using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Veterinaria.Models;

namespace Veterinaria.DAL.DataContext;

public partial class CitasVeterinariaContext : DbContext
{
    public CitasVeterinariaContext()
    {
    }

    public CitasVeterinariaContext(DbContextOptions<CitasVeterinariaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cita> Cita { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<HistoriaClinica> HistoriaClinicas { get; set; }

    public virtual DbSet<Mascota> Mascota { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Veterinario> Veterinarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasKey(e => e.IdCita);

            entity.ToTable("cita");

            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.FechaCita)
                .HasColumnType("datetime")
                .HasColumnName("fecha_cita");
            entity.Property(e => e.IdEstadoCita).HasColumnName("id_estado_cita");
            entity.Property(e => e.IdMascota).HasColumnName("id_mascota");
            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.IdVeterinario).HasColumnName("id_veterinario");
            entity.Property(e => e.MotivoConsultaCita)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("motivo_consulta_cita");

            entity.HasOne(d => d.IdEstadoCitaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdEstadoCita)
                .HasConstraintName("FK_cita_estado");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdMascota)
                .HasConstraintName("FK_cita_mascota");

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdServicio)
                .HasConstraintName("FK_cita_servicio");

            entity.HasOne(d => d.IdVeterinarioNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.IdVeterinario)
                .HasConstraintName("FK_cita_veterinario");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente);

            entity.ToTable("cliente");

            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.CorreoCliente)
                .HasMaxLength(50)
                .HasColumnName("correo_cliente");
            entity.Property(e => e.DireccionCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccion_cliente");
            entity.Property(e => e.NombreCleinte)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre_cleinte");
            entity.Property(e => e.TelefonoCliente)
                .HasMaxLength(50)
                .HasColumnName("telefono_cliente");
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.IdEstado);

            entity.ToTable("estado");

            entity.Property(e => e.IdEstado).HasColumnName("id_estado");
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre_estado");
        });

        modelBuilder.Entity<HistoriaClinica>(entity =>
        {
            entity.HasKey(e => e.IdHistoria);

            entity.ToTable("historia_clinica");

            entity.Property(e => e.IdHistoria).HasColumnName("id_historia");
            entity.Property(e => e.IdCita).HasColumnName("id_cita");
            entity.Property(e => e.IdMascota).HasColumnName("id_mascota");

            entity.HasOne(d => d.IdCitaNavigation).WithMany(p => p.HistoriaClinicas)
                .HasForeignKey(d => d.IdCita)
                .HasConstraintName("FK_historia_clinica_cita");

            entity.HasOne(d => d.IdMascotaNavigation).WithMany(p => p.HistoriaClinicas)
                .HasForeignKey(d => d.IdMascota)
                .HasConstraintName("FK_historia_clinica_mascota");
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.HasKey(e => e.IdMascota);

            entity.ToTable("mascota");

            entity.Property(e => e.IdMascota).HasColumnName("id_mascota");
            entity.Property(e => e.EspecieMascota)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("especie_mascota");
            entity.Property(e => e.FechaNacimientoMascota).HasColumnName("fecha_nacimiento_mascota");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.NombreMascota)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre_mascota");
            entity.Property(e => e.RazaMascota)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("raza_mascota");
            entity.Property(e => e.SexoMascota)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("sexo_mascota");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Mascota)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK_mascota_cliente");
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio);

            entity.ToTable("servicio");

            entity.Property(e => e.IdServicio).HasColumnName("id_servicio");
            entity.Property(e => e.CostoServicio)
                .HasColumnType("money")
                .HasColumnName("costo_servicio");
            entity.Property(e => e.NombreServicio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre_servicio");
        });

        modelBuilder.Entity<Veterinario>(entity =>
        {
            entity.HasKey(e => e.IdVeterinario);

            entity.ToTable("veterinario");

            entity.Property(e => e.IdVeterinario).HasColumnName("id_veterinario");
            entity.Property(e => e.EspecialidadVeterinario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("especialidad_veterinario");
            entity.Property(e => e.NombreVeterinario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre_veterinario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
