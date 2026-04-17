namespace Tat.Boilerplate.Common;

using System;

using Tat.Boilerplate.Common.Validation;

public sealed class Result<TValue> : Result
{
    internal Result(TValue value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        if (isSuccess)
        {
            // Technical validation
            value.ThrowIfDefault(nameof(value));
        }

        this.Value = value;
    }

    public TValue Value
    {
        get
        {
            if (this.IsSuccess)
            {
                return field;
            }

            throw new InvalidOperationException("Cannot access value of a failed result.");
        }
    }

    public static implicit operator Result<TValue>(TValue value)
    {
        if (value is null)
        {
            return Failure<TValue>(Error.NullValue);
        }

        return Success(value);
    }
}