namespace Clinic.Core.Models;

public class Doctor : MedicalStaff
{
    public string FirstName => Name;
    public string LastName => SurName;
    public new List<Appointment>? Appointments { get; set; }
    
    private string MakeReceipt() => "";
    private static HealthCard ShowPatientHealthCard(Person patient) => new() 
    { 
        AttendingPhysician = null
    };
}
