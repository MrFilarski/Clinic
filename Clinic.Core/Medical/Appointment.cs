namespace Clinic.Core.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public DateTime Time { get; set; }
    public required string Room { get; set; }
    public Doctor? Doctor { get; set; }
    public Person? Patient { get; set; }
}
