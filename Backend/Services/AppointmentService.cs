using Clinic.Backend.Models;
using Clinic.Backend.Context;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Backend.Services;

public class AppointmentService(ClinicDbContext dbContext)
{
    public async Task<List<Appointment>> GetAllAppointmentAsync()
        => await dbContext.Appointments.ToListAsync();

    public async Task<Appointment> GetAppointment(int id)
        => (await dbContext.Appointments.FindAsync(id))!;


    public async Task AddAppointmentAsync(Appointment appointment)
    {
        dbContext.Appointments.Add(appointment);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAppointmentAsync(Appointment appointment)
    {
        dbContext.Entry(appointment).State = EntityState.Modified;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAppointmentAsync(int id)
    {
        var appointment = await dbContext.Appointments.FindAsync(id);
        if (appointment != null)
        {
            dbContext.Appointments.Remove(appointment);
            await dbContext.SaveChangesAsync();
        }
    }
}