using System.Globalization;
using Caso2.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Caso2.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private static readonly string[] FormatosFechaCita =
    [
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-ddTHH:mm",
        "yyyy-MM-ddTHH:mm:ss"
    ];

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

        var fechaCitaConverter = new ValueConverter<DateTime, string>(
            v => v.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            s => ConvertirTextoAFecha(s));

        modelBuilder.Entity<Dueno>(entity =>
        {
            entity.ToTable("Owners", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_Owners_FullName",
                    "length(trim(FullName)) > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Owners_PhoneNumber",
                    "length(PhoneNumber) = 8 AND PhoneNumber GLOB '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            entity.HasKey(d => d.IdDueno);

            entity.Property(d => d.IdDueno)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            entity.Property(d => d.Nombre)
                .HasColumnName("FullName")
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(d => d.Telefono)
                .HasColumnName("PhoneNumber")
                .IsRequired()
                .HasMaxLength(8);

            entity.Property(d => d.FechaRegistro)
                .HasColumnName("CreatedAt")
                .IsRequired()
                .HasDefaultValueSql("datetime('now')")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.ToTable("Pets", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_Pets_Name", "length(trim(Name)) > 0");
                tableBuilder.HasCheckConstraint("CK_Pets_Species", "length(trim(Species)) > 0");
                tableBuilder.HasCheckConstraint("CK_Pets_Age", "Age >= 0");
            });

            entity.HasKey(m => m.IdMascota);

            entity.Property(m => m.IdMascota)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            entity.Property(m => m.IdDueno)
                .HasColumnName("OwnerId")
                .IsRequired();

            entity.Property(m => m.Nombre)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(m => m.Especie)
                .HasColumnName("Species")
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(m => m.Edad)
                .HasColumnName("Age")
                .IsRequired();

            entity.HasOne(m => m.Dueno)
                .WithMany(d => d.Mascotas)
                .HasForeignKey(m => m.IdDueno)
                .HasConstraintName("FK_Pets_Owners")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(m => m.IdDueno)
                .HasDatabaseName("IX_Pets_OwnerId");
        });

        modelBuilder.Entity<CitaMedica>(entity =>
        {
            entity.ToTable("Appointments", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_Appointments_Reason", "length(trim(Reason)) > 0");
                tableBuilder.HasCheckConstraint(
                    "CK_Appointments_Status",
                    "Status IN ('Scheduled', 'Completed', 'Cancelled')");
            });

            entity.HasKey(c => c.IdCita);

            entity.Property(c => c.IdCita)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            entity.Property(c => c.IdMascota)
                .HasColumnName("PetId")
                .IsRequired();

            entity.Property(c => c.FechaHora)
                .HasColumnName("AppointmentDate")
                .HasColumnType("TEXT")
                .HasConversion(fechaCitaConverter)
                .IsRequired();

            entity.Property(c => c.Motivo)
                .HasColumnName("Reason")
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(c => c.Notas)
                .HasColumnName("Notes")
                .HasMaxLength(500);

            entity.Property(c => c.Estado)
                .HasColumnName("Status")
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");

            entity.HasOne(c => c.Mascota)
                .WithMany(m => m.CitasMedicas)
                .HasForeignKey(c => c.IdMascota)
                .HasConstraintName("FK_Appointments_Pets")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => new { c.IdMascota, c.FechaHora })
                .IsUnique()
                .HasDatabaseName("UQ_Appointments_Pet_DateTime");

            entity.HasIndex(c => c.FechaHora)
                .HasDatabaseName("IX_Appointments_Date");
        });
    }

    private static DateTime ConvertirTextoAFecha(string valor)
    {
        if (DateTime.TryParseExact(
                valor,
                FormatosFechaCita,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var fechaExacta))
        {
            return fechaExacta;
        }

        if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
        {
            return fecha;
        }

        return DateTime.MinValue;
    }
}
