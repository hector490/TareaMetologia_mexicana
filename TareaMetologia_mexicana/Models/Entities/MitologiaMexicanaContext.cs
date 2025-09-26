using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace TareaMetologia_mexicana.Models.Entities;

public partial class MitologiaMexicanaContext : DbContext
{
    public MitologiaMexicanaContext()
    {
    }

    public MitologiaMexicanaContext(DbContextOptions<MitologiaMexicanaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CivilizacionDios> CivilizacionDios { get; set; }

    public virtual DbSet<Civilizaciones> Civilizaciones { get; set; }

    public virtual DbSet<Dioses> Dioses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=mitologia_mexicana;user=root;password=root;port=8080", Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.5.2-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<CivilizacionDios>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("civilizacion_dios");

            entity.HasIndex(e => e.IdCivilizacion, "fk_civilizacion");

            entity.HasIndex(e => e.IdDios, "fk_dios");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IdCivilizacion)
                .HasColumnType("int(11)")
                .HasColumnName("id_civilizacion");
            entity.Property(e => e.IdDios)
                .HasColumnType("int(11)")
                .HasColumnName("id_dios");
            entity.Property(e => e.NombreLocal)
                .HasMaxLength(100)
                .HasColumnName("nombre_local");

            entity.HasOne(d => d.IdCivilizacionNavigation).WithMany(p => p.CivilizacionDios)
                .HasForeignKey(d => d.IdCivilizacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_civilizacion");

            entity.HasOne(d => d.IdDiosNavigation).WithMany(p => p.CivilizacionDios)
                .HasForeignKey(d => d.IdDios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_dios");
        });

        modelBuilder.Entity<Civilizaciones>(entity =>
        {
            entity.HasKey(e => e.IdCivilizacion).HasName("PRIMARY");

            entity.ToTable("civilizaciones");

            entity.Property(e => e.IdCivilizacion)
                .HasColumnType("int(11)")
                .HasColumnName("id_civilizacion");
            entity.Property(e => e.Capital)
                .HasMaxLength(255)
                .HasColumnName("capital");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Lengua)
                .HasMaxLength(100)
                .HasColumnName("lengua");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PeriodoFin)
                .HasColumnType("int(11)")
                .HasColumnName("periodo_fin");
            entity.Property(e => e.PeriodoInicio)
                .HasColumnType("int(11)")
                .HasColumnName("periodo_inicio");
            entity.Property(e => e.Region)
                .HasMaxLength(255)
                .HasColumnName("region");
        });

        modelBuilder.Entity<Dioses>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("dioses");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Dominio)
                .HasMaxLength(150)
                .HasColumnName("dominio");
            entity.Property(e => e.Genero)
                .HasColumnType("enum('Masculino','Femenino','Dual','Otro')")
                .HasColumnName("genero");
            entity.Property(e => e.NombreGeneral)
                .HasMaxLength(100)
                .HasColumnName("nombre_general");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
