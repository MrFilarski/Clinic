using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace Clinic.Models;

public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
{
    public DbSet<Availability> Availabilities { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<WebApplication.Models.Clinic> Clinics { get; set; }
    public DbSet<Person> Persons { get; set; }
    public DbSet<Receptionist> Receptionists { get; set; }
    public DbSet<MedicalStaff> MedicalStaffs { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Nurse> Nurses { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<MedicalConsultation> MedicalConsultations { get; set; }
    public DbSet<HealthCard> HealthCards { get; set; }
    public DbSet<Settlement> Settlements { get; set; }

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

        modelBuilder.Entity<WebApplication.Models.Clinic>()
            .HasOne(c => c.Address)
            .WithMany()
            .HasForeignKey(c => c.Id);

        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.HealthCard)
            .WithOne(h => h.AttendingPhysician)
            .HasForeignKey<HealthCard>(h => h.Id);
    }
}