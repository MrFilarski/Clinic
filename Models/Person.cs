using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication.Models;

[Table("Osoba")]
public class Person
{
    [Key] public int Id { get; set; }
    public string Name { get; set; }
    public string SurName { get; set; }
    public string Pesel { get; set; }
    public int Age { get; set; }
    public Address Adress { get; set; }
    public int Salary { get; set; }
    public Contact Contact { get; set; }
    public List<Availability> Availabilities { get; set; }
    public HealthCard HealthCard { get; set; }
    public List<Appointment>? Appointments { get; set; }
    public List<MedicalConsultation>? AppointmentsMedicalConsultations { get; set; }
    public Clinic Clinic;
}