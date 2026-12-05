using Caso2.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Caso2.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dueno> Duenos => Set<Dueno>();

    public DbSet<Mascota> Mascotas => Set<Mascota>();

    public DbSet<CitaMedica> CitasMedicas => Set<CitaMedica>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dueno>(entity =>
        {
            entity.ToTable("Duenos", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Duenos_Telefono",
                    "LEN([Telefono]) = 8 AND [Telefono] NOT LIKE '%[^0-9]%'");
            });

            entity.HasKey(d => d.IdDueno);

            entity.Property(d => d.IdDueno)
                .UseIdentityColumn();

            entity.Property(d => d.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(d => d.Telefono)
                .IsRequired()
                .HasMaxLength(8)
                .IsUnicode(false);

            entity.HasIndex(d => d.Nombre)
                .HasDatabaseName("IX_Duenos_Nombre");
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.ToTable("Mascotas", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_Mascotas_Edad", "[Edad] >= 0");
            });

            entity.HasKey(m => m.IdMascota);

            entity.Property(m => m.IdMascota)
                .UseIdentityColumn();

            entity.Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(m => m.Especie)
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(m => m.Edad)
                .IsRequired();

            entity.HasOne(m => m.Dueno)
                .WithMany(d => d.Mascotas)
                .HasForeignKey(m => m.IdDueno)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(m => m.IdDueno)
                .HasDatabaseName("IX_Mascotas_IdDueno");
        });

        modelBuilder.Entity<CitaMedica>(entity =>
        {
            entity.ToTable("CitasMedicas");

            entity.HasKey(c => c.IdCita);

            entity.Property(c => c.IdCita)
                .UseIdentityColumn();

            entity.Property(c => c.FechaHora)
                .IsRequired()
                .HasColumnType("datetime2(0)");

            entity.Property(c => c.Motivo)
                .IsRequired()
                .HasMaxLength(300);

            entity.HasOne(c => c.Mascota)
                .WithMany(m => m.CitasMedicas)
                .HasForeignKey(c => c.IdMascota)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => new { c.IdMascota, c.FechaHora })
                .IsUnique()
                .HasDatabaseName("UQ_CitasMedicas_IdMascota_FechaHora");

            entity.HasIndex(c => c.FechaHora)
                .HasDatabaseName("IX_CitasMedicas_FechaHora");
        });
    }
}
