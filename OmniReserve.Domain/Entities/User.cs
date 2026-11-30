
using OmniReserve.Domain.ValueObjects;
using OmniReserve.Domain.Constants;

namespace OmniReserve.Domain.Entities;

public class User
{
    public Guid Id {get; set;}
    public string FirstName {get; set;}
    public string LastName {get; set;}
    public EmailAddress Email {get;  set;}
    public string PasswordHash {get;  private set;}
    public string Role {get; private set;}
    public ICollection<Reservation> Reservations {get; private set;} = new List<Reservation>();

    public User(string firstName, string lastName, EmailAddress email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentNullException(nameof(passwordHash));

        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = Roles.Client; // Asigna el rol por defecto
    }

    public void prometeToAdmin()
    {
        Role = Roles.Admin;
    }
}

