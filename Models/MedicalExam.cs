namespace WebApplication.Models;

public class MedicalExam
{
    public int Id { get; set; }
    public DateTime Execute { get; set; }
    public string Type { get; set; }
    public int Result { get; set; }
    public string? Consultation { get; set; }
    public string? Referral { get; set; }
    public HealthCard HealthCard { get; set; }
}