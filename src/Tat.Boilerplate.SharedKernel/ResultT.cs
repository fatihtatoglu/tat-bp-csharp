namespace Tat.Boilerplate.SharedKernel;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class Result<TValue> : Result
{
    private readonly TValue value;

    internal Result(TValue value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        if (isSuccess)
        {
            // Technical validation
            value.ThrowIfDefault(nameof(value));
        }

        this.value = value;
    }

    public TValue Value
    {
        get
        {
            if (this.IsSuccess)
            {
                return this.value;
            }

            throw new InvalidOperationException("Cannot access value of a failed result.");
        }
    }

    public static implicit operator Result<TValue>(TValue value)
    {
        if (ReferenceEquals(value, null))
        {
            return Failure<TValue>(Error.NullValue);
        }

        return Success(value);
    }
}
