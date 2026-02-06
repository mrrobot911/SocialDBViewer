namespace SocialDBViewer.Domain.Common;

public sealed class Result<T>
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, Error error)
    {
        if (isSuccess && value is null)
        {
            throw new InvalidOperationException("Success result cannot have null value.");
        }

        _value = value;
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public T Value
    {
        get
        {
            if (!IsSuccess)
            {
                throw new InvalidOperationException("The value of a failure result can not be accessed.");
            }

            return _value!;
        }
    }

    public Error Error { get; }

    public static Result<T> Success(T value) => new(value, true, Error.None);

    public static Result<T> Failure(Error error) => new(default!, false, error);

    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess(Value) : onFailure(Error);
}
