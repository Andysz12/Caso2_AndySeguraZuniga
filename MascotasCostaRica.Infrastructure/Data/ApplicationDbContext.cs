using MascotasCostaRica.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dueno> Duenos => Set<Dueno>();

    public DbSet<Mascota> Mascotas => Set<Mascota>();

    public DbSet<Cita> Citas => Set<Cita>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dueno>(entity =>
        {
            entity.ToTable("Duenos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Telefono).HasMaxLength(8).IsRequired();
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.ToTable("Mascotas", table =>
                table.HasCheckConstraint("CK_Mascotas_Edad_NoNegativa", "[Edad] >= 0"));

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Especie).HasMaxLength(60).IsRequired();

            entity.HasOne(e => e.Dueno)
                .WithMany(d => d.Mascotas)
                .HasForeignKey(e => e.DuenoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.ToTable("Citas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Motivo).HasMaxLength(500).IsRequired();

            // Evita duplicados para la misma mascota, fecha y hora, incluso con solicitudes simultáneas.
            entity.HasIndex(e => new { e.MascotaId, e.FechaHora })
                .IsUnique()
                .HasDatabaseName("IX_Citas_Mascota_FechaHora");

            entity.HasOne(e => e.Mascota)
                .WithMany(m => m.Citas)
                .HasForeignKey(e => e.MascotaId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
