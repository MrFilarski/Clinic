using Clinic.Backend.Models;
using Clinic.Backend.Context;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Backend.Services;

public class PersonService(ClinicDbContext dbContext)
{
    public async Task<List<Person>> GetAllPersonAsync()
        => await dbContext.Persons.ToListAsync();

    public async Task<Person> GetPerson(int id)
        => (await dbContext.Persons.FindAsync(id))!;


    public async Task AddPersonAsync(Person p)
    {
        dbContext.Persons.Add(p);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdatePersonAsync(Person p)
    {
        dbContext.Entry(p).State = EntityState.Modified;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeletePersonAsync(int id)
    {
        var person = await dbContext.Persons.FindAsync(id);
        if (person != null)
        {
            dbContext.Persons.Remove(person);
            await dbContext.SaveChangesAsync();
        }
    }
}