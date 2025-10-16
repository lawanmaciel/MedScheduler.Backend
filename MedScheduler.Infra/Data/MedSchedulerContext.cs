using Microsoft.EntityFrameworkCore;
using MedScheduler.Domain.Entities;

namespace MedScheduler.Infra.Data
{
    public class MedSchedulerContext(DbContextOptions<MedSchedulerContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<PatientSchedule> PatientSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Type).HasConversion<string>();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Specialty).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Crm).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.Crm).IsUnique();
                
                entity.HasOne(e => e.User)
                      .WithOne(e => e.Doctor)
                      .HasForeignKey<Doctor>(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.User)
                      .WithOne(e => e.Patient)
                      .HasForeignKey<Patient>(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DoctorSchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StartTime).IsRequired();
                entity.Property(e => e.EndTime).IsRequired();
                entity.Property(e => e.IsAvailable).HasDefaultValue(true);
                
                entity.HasOne(e => e.Doctor)
                      .WithMany(e => e.Schedules)
                      .HasForeignKey(e => e.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PatientSchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.IsCancelled).HasDefaultValue(false);
                
                entity.Ignore(e => e.UpdatedAt);
                
                entity.HasOne(e => e.Patient)
                      .WithMany()
                      .HasForeignKey(e => e.PatientId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.DoctorSchedule)
                      .WithMany()
                      .HasForeignKey(e => e.DoctorScheduleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}