using Clinic.Context;
using Clinic.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Services;

public class PersonService(MyDbContext dbContext)
{
    public async Task<List<Person>> GetAllPersonAsync()
        => await dbContext.People.ToListAsync();

    public async Task<Person> GetAppointment(int id)
        => (await dbContext.People.FindAsync(id))!;


    public async Task AddPersonAsync(Person p)
    {
        dbContext.People.Add(p);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdatePersonAsync(Person p)
    {
        dbContext.Entry(p).State = EntityState.Modified;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeletePersonAsync(int id)
    {
        var person = await dbContext.People.FindAsync(id);
        if (person != null)
        {
            dbContext.People.Remove(person);
            await dbContext.SaveChangesAsync();
        }
    }
}