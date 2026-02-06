namespace SocialDBViewer.Domain.Entities;

using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Enums;
using SocialDBViewer.Domain.Exceptions;
using SocialDBViewer.Domain.ValueObjects;

public sealed class User
{
    private User()
    {
        Name = null!; // EF placeholder
    }

    private User(FullName name, Gender gender, DateTime dateOfBirth)
    {
        Name = name;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        LastVisit = DateTime.UtcNow;
        Online = false;
    }

    public int UserId { get; private set; }

    public FullName Name { get; private set; }

    public Gender Gender { get; private set; }

    public DateTime DateOfBirth { get; private set; }

    public DateTime LastVisit { get; private set; }

    public bool Online { get; private set; }

    public static Result<User> Create(string fullName, Gender gender, DateTime dateOfBirth)
    {
        var nameResult = FullName.Create(fullName);
        if (nameResult.IsFailure)
        {
            return Result<User>.Failure(nameResult.Error);
        }

        var birthResult = ValidateBirthDate(dateOfBirth);
        if (birthResult.IsFailure)
        {
            return Result<User>.Failure(birthResult.Error);
        }

        return Result<User>.Success(new User(nameResult.Value, gender, birthResult.Value));
    }

    public static Result<User> Create(string firstName, string lastName, Gender gender, DateTime dateOfBirth)
    {
        var nameResult = FullName.Create(firstName, lastName);
        if (nameResult.IsFailure)
        {
            return Result<User>.Failure(nameResult.Error);
        }

        var birthResult = ValidateBirthDate(dateOfBirth);
        if (birthResult.IsFailure)
        {
            return Result<User>.Failure(birthResult.Error);
        }

        return Result<User>.Success(new User(nameResult.Value, gender, birthResult.Value));
    }

    public Result UpdateName(string firstName, string lastName)
    {
        var nameResult = FullName.Create(firstName, lastName);
        if (nameResult.IsFailure)
        {
            return Result.Failure(nameResult.Error);
        }

        Name = nameResult.Value;
        return Result.Success();
    }

    private static Result<DateTime> ValidateBirthDate(DateTime dateOfBirth)
    {
        if (dateOfBirth > DateTime.UtcNow.AddYears(-5))
        {
            return Result<DateTime>.Failure(UserErrors.InvalidBirthDate(dateOfBirth));
        }

        if (dateOfBirth < DateTime.UtcNow.AddYears(-120))
        {
            return Result<DateTime>.Failure(UserErrors.InvalidBirthDate(dateOfBirth));
        }

        return Result<DateTime>.Success(dateOfBirth);
    }
}
