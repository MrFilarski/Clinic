namespace WebApplication.Models;

public class Availability
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public List<DayOfWeek> ReceptionistHours { get; set; }
    public List<Person>? Persons { get; set; }
}