namespace WebApplication.Models;

public class HealthCard
{
    public int Id { get; set; }
    public Doctor AttendingPhysician { get; set; }
    public List<MedicalExam>? MedicalExams { get; set; }
}