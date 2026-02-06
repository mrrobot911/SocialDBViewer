namespace SocialDBViewer.Domain.Common;

using SocialDBViewer.Domain.Enums;

public sealed record Error
{
    private static readonly Error _none = new(string.Empty, string.Empty, ErrorType.None);
    private static readonly Error _nullValue = new("General.NullValue", "Null value was provided", ErrorType.Validation);

    private readonly string _code;
    private readonly string _description;
    private readonly ErrorType _type;

    private Error(string code, string description, ErrorType type)
    {
        _code = code;
        _description = description;
        _type = type;
    }

    public static Error None => _none;

    public static Error NullValue => _nullValue;

    public string Code => _code;

    public string Description => _description;

    public ErrorType Type => _type;

    public static implicit operator Result(Error error) => Result.Failure(error);

    public static Error Validation(string code, string description)
        => new(code, description, ErrorType.Validation);

    public static Error NotFound(string code, string description)
        => new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description)
        => new(code, description, ErrorType.Conflict);

    public static Error Failure(string code, string description)
        => new(code, description, ErrorType.Failure);

    public static Error Aggregate(IEnumerable<Error> errors)
    {
        var aggregatedDescriptions = string.Join("; ", errors.Select(e => e.Description));
        var aggregatedCodes = string.Join(", ", errors.Select(e => e.Code));
        var type = errors.FirstOrDefault()?.Type ?? ErrorType.Validation;

        return new Error(
            $"Aggregate.{aggregatedCodes}",
            $"Multiple errors: {aggregatedDescriptions}",
            type);
    }
}
