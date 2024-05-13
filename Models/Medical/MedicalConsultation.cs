namespace WebApplication.Models;

public class MedicalConsultation
{
    public int Id { get; set; }
    public DateTime Creation { get; set; }
    public string Status { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public string Symptoms { get; set; }
    
    public Person Patient { get; set; }
    public Doctor Doctor { get; set; }
}