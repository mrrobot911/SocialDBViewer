namespace SocialDBViewer.Domain.Entities;

using SocialDBViewer.Domain.Enums;
using SocialDBViewer.Domain.ValueObjects;

public sealed class User
{
    public User(FullName name, Gender gender, DateTime date)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Gender = gender;
        SetDateOfBirth(date);
        LastVisit = DateTime.UtcNow;
        Online = false;
    }

    private User()
    {
        Name = null!;
    } // for EF core;

    public int UserId { get; private set; }

    public FullName Name { get; private set; }

    public Gender Gender { get; private set; }

    public DateTime DateOfBirth { get; private set; }

    public DateTime LastVisit { get; private set; }

    public bool Online { get; private set; }

    public void UpdateName(string firstName, string lastName)
    {
        Name = new FullName(firstName, lastName);
    }

    private void SetDateOfBirth(DateTime dateOfBirth)
    {
        if (dateOfBirth > DateTime.UtcNow.AddYears(-5))
        {
            throw new ArgumentException("Некорректная дата рождения", nameof(dateOfBirth));
        }

        if (dateOfBirth < DateTime.UtcNow.AddYears(-120))
        {
            throw new ArgumentException("Некорректная дата рождения", nameof(dateOfBirth));
        }

        DateOfBirth = dateOfBirth;
    }
}
