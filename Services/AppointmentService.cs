using Clinic.Context;
using Clinic.Entities;
using Clinic.Models;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace Clinic.Services;

public class AppointmentService(MyDbContext dbContext)
{
    public async Task<List<Visit>> GetAllAppointmentAsync()
        => await dbContext.Visits.ToListAsync();

    public async Task<Visit> GetAppointment(int id)
        => (await dbContext.Visits.FindAsync(id))!;


    public async Task AddAppointmentAsync(Visit appointment)
    {
        dbContext.Visits.Add(appointment);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAppointmentAsync(Appointment appointment)
    {
        dbContext.Entry(appointment).State = EntityState.Modified;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAppointmentAsync(int id)
    {
        var appointment = await dbContext.Visits.FindAsync(id);
        if (appointment != null)
        {
            dbContext.Visits.Remove(appointment);
            await dbContext.SaveChangesAsync();
        }
    }
}