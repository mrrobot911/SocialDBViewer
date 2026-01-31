namespace SocialDBViewer.Domain.ValueObjects;

using System.Text.RegularExpressions;

public sealed record FullName
{
    private const int MaxWordLength = 50;
    private const int MinWordLength = 1;
    private const int MaxTotalWords = 2;

    public FullName(string firstName, string lastName)
    {
        ValidateNamePart(firstName, "Имя");
        ValidateNamePart(lastName, "Фамилия");
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Full = $"{firstName} {lastName}";
    }

    public FullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя не может быть пустым", nameof(fullName));
        }

        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || parts.Length > MaxTotalWords)
        {
            throw new ArgumentException($"Имя должно содержать от 1 до {MaxTotalWords} слов", nameof(fullName));
        }

        ValidateNamePart(parts[0], "Имя");
        string? lastName = parts.Length > 1 ? parts[1] : null;
        if (lastName != null)
        {
            ValidateNamePart(lastName, "Фамилия");
        }

        FirstName = parts[0].Trim();
        LastName = lastName?.Trim();
        Full = lastName == null ? parts[0] : $"{parts[0]} {lastName}";
    }

    public string FirstName { get; private set; }

    public string? LastName { get; private set; }

    public string Full { get; private set; }

    public bool Contains(string searchTerm, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return false;
        }

        return FirstName.Contains(searchTerm, comparison) ||
               (LastName?.Contains(searchTerm, comparison) ?? false);
    }

    public override string ToString() => Full;

    public void Deconstruct(out string firstName, out string? lastName)
    {
        firstName = FirstName;
        lastName = LastName;
    }

    private static void ValidateNamePart(string? namePart, string fieldName, bool isOptional = false)
    {
        if (isOptional && namePart == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(namePart))
        {
            throw new ArgumentException($"{fieldName} не может быть пустым", fieldName);
        }

        var trimmed = namePart.Trim();

        if (trimmed.Length < MinWordLength || trimmed.Length > MaxWordLength)
        {
            throw new ArgumentException(
                $"{fieldName} должно быть от {MinWordLength} до {MaxWordLength} символов",
                fieldName);
        }

        if (!Regex.IsMatch(trimmed, @"^[\p{L}\s\-']+$"))
        {
            throw new ArgumentException(
                $"{fieldName} содержит недопустимые символы. Разрешены только буквы, дефис и апостроф",
                fieldName);
        }

        if (!trimmed.Any(char.IsLetter))
        {
            throw new ArgumentException($"{fieldName} должно содержать хотя бы одну букву", fieldName);
        }
    }
}
