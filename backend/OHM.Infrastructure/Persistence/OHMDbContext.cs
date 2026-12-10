
using Microsoft.EntityFrameworkCore;
using OHM.Domain.Entities;

namespace OHM.Infrastructure.Persistence;

public class OHMDbContext : DbContext
{
    public OHMDbContext(DbContextOptions<OHMDbContext> options)
        : base(options)
    {
    }

    public DbSet<IndustrialEquipment> Equipment => Set<IndustrialEquipment>();
    public DbSet<Pump> Pumps => Set<Pump>();
    public DbSet<ElectricMotor> ElectricMotors => Set<ElectricMotor>();
    public DbSet<Sensor> Sensors => Set<Sensor>();
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();
     public DbSet<AnomalyAssessment> AnomalyAssessments => Set<AnomalyAssessment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IndustrialEquipment>(entity =>
        {
            entity.ToTable("IndustrialEquipment");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.EquipmentCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(e => e.EquipmentCode)
                .IsUnique();

            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsRequired();
        });

        modelBuilder.Entity<Pump>()
            .ToTable("Pumps");

        modelBuilder.Entity<ElectricMotor>()
            .ToTable("ElectricMotors");

        modelBuilder.Entity<Sensor>(entity =>
        {
            entity.ToTable("Sensors");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.SensorCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(s => s.Unit)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(s => s.SensorCode)
                .IsUnique();

            entity.HasOne<IndustrialEquipment>()
                .WithMany()
                .HasForeignKey(s => s.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SensorReading>(entity =>
        {
            entity.ToTable("SensorReadings");
            entity.HasKey(r => r.Id);

            entity.HasOne<Sensor>()
                .WithMany()
                .HasForeignKey(r => r.SensorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(r => new { r.SensorId, r.Timestamp });
        });

modelBuilder.Entity<AnomalyAssessment>(entity =>
{
    entity.ToTable("AnomalyAssessments");

    entity.HasKey(a => a.Id);

    entity.HasOne<IndustrialEquipment>()
        .WithMany()
        .HasForeignKey(a => a.EquipmentId)
        .OnDelete(DeleteBehavior.Restrict);

    entity.Property(a => a.ModelName)
        .HasMaxLength(100)
        .IsRequired();

    entity.Property(a => a.Explanation)
        .HasMaxLength(1000)
        .IsRequired();

    entity.Property(a => a.Status)
        .HasConversion<int>()
        .IsRequired();

    entity.HasIndex(a => new
    {
        a.EquipmentId,
        a.AssessmentTimestamp
    });
});

    }
}
