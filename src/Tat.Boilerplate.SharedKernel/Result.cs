namespace Tat.Boilerplate.SharedKernel;

using System;

using Tat.Boilerplate.SharedKernel.Validation;

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        // Technical validation
        error.ThrowIfDefault(nameof(error));

        // Domain Validation
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("Successful result cannot have an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("Failed result must have an error.");
        }

        this.IsSuccess = isSuccess;
        this.Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure
    {
        get
        {
            return !this.IsSuccess;
        }
    }

    public Error Error { get; }

    public static Result Success()
    {
        return new Result(true, Error.None);
    }

    public static Result<TValue> Success<TValue>(TValue value)
    {
        return new Result<TValue>(value, true, Error.None);
    }

    public static Result Failure(Error error)
    {
        return new Result(false, error);
    }

    public static Result<TValue> Failure<TValue>(Error error)
    {
        return new Result<TValue>(default(TValue), false, error);
    }
}
