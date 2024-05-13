namespace WebApplication.Models;

public class Doctor : MedicalStaff
{
    private string MakeReceipt() => "";
    private static HealthCard ShowPatientHealthCard(Person patient) => new();
}