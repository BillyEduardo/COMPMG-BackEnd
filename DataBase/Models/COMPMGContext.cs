using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace DataBase.Models
{
    public partial class COMPMGContext : DbContext
    {
        public COMPMGContext()
        {
        }

        public COMPMGContext(DbContextOptions<COMPMGContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Empresas> Empresas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empresas>(entity =>
            {
                entity.HasIndex(e => e.Rnc)
                    .HasName("UQ__Empresas__CAFF69506FE26AA9")
                    .IsUnique();

                entity.Property(e => e.ActividadEconomica)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Categoria).HasMaxLength(100);

                entity.Property(e => e.EsquemaPago)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FechaCreacion)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.NombreComercial)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.NombreEmpresa)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.RamaGubernamental)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Rnc)
                    .IsRequired()
                    .HasColumnName("RNC")
                    .HasMaxLength(20);

                entity.Property(e => e.UltimaActualizacion).HasColumnType("datetime");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
