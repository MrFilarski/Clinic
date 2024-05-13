namespace WebApplication.Models;

public class Clinic
{
    public int Id { get; set; }
    public Address Address { get; set; }
    public TimeOnly OpeningHours { get; set; }
    public List<Person> Persons { get; set; }
}