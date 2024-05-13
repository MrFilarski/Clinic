using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace WebApplication.Models;

public class Contact
{
    public int Id { get; set; }
    [EmailAddress] public string Email { get; set; }
    [Phone] public string PhoneNumber { get; set; }

    public Person Person { get; set; }
}