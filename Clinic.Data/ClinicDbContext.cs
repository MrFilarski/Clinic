using Microsoft.EntityFrameworkCore;
using Clinic.Core.Models;

namespace Clinic.Data;

public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
{
    public DbSet<Availability> Availabilities { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Core.Models.Clinic> Clinics { get; set; }
    public DbSet<Person> Persons { get; set; }
    public DbSet<Receptionist> Receptionists { get; set; }
    public DbSet<MedicalStaff> MedicalStaffs { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Nurse> Nurses { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<MedicalConsultation> MedicalConsultations { get; set; }
    public DbSet<HealthCard> HealthCards { get; set; }
    public DbSet<Settlement> Settlements { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>()
            .HasOne(p => p.Contact)
            .WithOne(c => c.Person)
            .HasForeignKey<Contact>(c => c.Id);

        modelBuilder.Entity<Person>()
            .HasOne(p => p.Adress)
            .WithMany()
            .HasForeignKey(p => p.Id);

        modelBuilder.Entity<Clinic.Core.Models.Clinic>()
            .HasOne(c => c.Address)
            .WithMany()
            .HasForeignKey(c => c.Id);

        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.HealthCard)
            .WithOne(h => h.AttendingPhysician)
            .HasForeignKey<HealthCard>(h => h.Id);

        // User entity configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            
            entity.HasIndex(u => u.Email)
                .IsUnique();
                
            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);
                
            entity.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(u => u.PasswordHash)
                .IsRequired();
                
            entity.Property(u => u.PhoneNumber)
                .HasMaxLength(20);
                
            entity.Property(u => u.PESEL)
                .HasMaxLength(11);
                
            entity.Property(u => u.Role)
                .HasConversion<string>();
        });

        // User-Appointment relationship
        modelBuilder.Entity<Appointment>()
            .HasOne<User>()
            .WithMany(u => u.Appointments)
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        // Fix cascade issues in MedicalConsultation
        modelBuilder.Entity<MedicalConsultation>()
            .HasOne(mc => mc.Doctor)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MedicalConsultation>()
            .HasOne(mc => mc.Patient)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);
    }
}