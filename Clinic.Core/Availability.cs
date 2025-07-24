namespace Clinic.Core.Models;

public class Availability
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public required List<DayOfWeek> ReceptionistHours { get; set; } = new();
    public List<Person>? Persons { get; set; }
}
