namespace SocialDBViewer.Domain.ValueObjects;

using System.Text.RegularExpressions;
using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Exceptions;

public sealed record FullName
{
    private const int MaxWordLength = 50;
    private const int MinWordLength = 1;
    private const int MaxTotalWords = 2;

    private FullName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        Full = $"{firstName} {lastName}".Trim();
    }

    public string FirstName { get; }

    public string LastName { get; }

    public string Full { get; }

    public static Result<FullName> Create(string firstName, string lastName)
    {
        var errors = new List<Error>();

        if (!IsValidNamePart(firstName, out var err1))
        {
            errors.Add(err1 ?? UserErrors.InvalidName("First name", firstName, "invalid format"));
        }

        if (!IsValidNamePart(lastName, out var err2))
        {
            errors.Add(err2 ?? UserErrors.InvalidName("Last name", lastName, "invalid format"));
        }

        if (errors.Any())
        {
            return Result<FullName>.Failure(Error.Aggregate(errors));
        }

        return Result<FullName>.Success(new FullName(firstName.Trim(), lastName.Trim()));
    }

    public static Result<FullName> Create(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result<FullName>.Failure(
                UserErrors.InvalidName("Full name", fullName, "cannot be empty"));
        }

        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || parts.Length > MaxTotalWords)
        {
            return Result<FullName>.Failure(
                UserErrors.InvalidName("Full name", fullName, $"must contain 1 to {MaxTotalWords} words"));
        }

        return Create(parts[0], parts.Length > 1 ? parts[1] : string.Empty);
    }

    public static FullName UnsafeCreate(string fullNameFromDb)
    {
        if (string.IsNullOrWhiteSpace(fullNameFromDb))
        {
            return new FullName("Unknown", string.Empty);
        }

        var parts = fullNameFromDb.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        string first = parts.Length > 0 ? parts[0] : string.Empty;
        string last = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;

        return new FullName(first, last);
    }

    private static bool IsValidNamePart(string? namePart, out Error? error)
    {
        error = null;

        if (string.IsNullOrWhiteSpace(namePart))
        {
            error = UserErrors.InvalidName("Name part", namePart ?? string.Empty, "cannot be empty");
            return false;
        }

        var trimmed = namePart.Trim();

        if (trimmed.Length < MinWordLength || trimmed.Length > MaxWordLength)
        {
            error = UserErrors.InvalidName(
                "Name part",
                trimmed,
                $"must be between {MinWordLength} and {MaxWordLength} characters");
            return false;
        }

        if (!Regex.IsMatch(trimmed, @"^[\p{L}\s\-']+$"))
        {
            error = UserErrors.InvalidName(
                "Name part",
                trimmed,
                "contains invalid characters. Only letters, spaces, hyphens and apostrophes are allowed");
            return false;
        }

        if (!trimmed.Any(char.IsLetter))
        {
            error = UserErrors.InvalidName(
                "Name part",
                trimmed,
                "must contain at least one letter");
            return false;
        }

        return true;
    }
}
