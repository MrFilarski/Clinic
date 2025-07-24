using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace Clinic.Core.Models;

public class Contact
{
    public int Id { get; set; }
    [EmailAddress] public required string Email { get; set; }
    [Phone] public required string PhoneNumber { get; set; }

    public Person? Person { get; set; }
}
