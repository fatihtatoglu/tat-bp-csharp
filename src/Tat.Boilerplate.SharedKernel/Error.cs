namespace Tat.Boilerplate.SharedKernel;

using Tat.Boilerplate.SharedKernel.Validation;

public sealed class Error
{
    public static readonly Error None = new Error("Error.None", "none");

    public static readonly Error NullValue = new Error("Error.NullValue", "The specified result value is null.");

    public Error(string code, string message)
    {
        // Technical Validation
        code.ThrowIfNullOrWhiteSpace(nameof(code));
        message.ThrowIfNullOrWhiteSpace(nameof(message));

        // Domain Validation
        code.ThrowIfLengthOutOfRange(nameof(code), 3, 256);
        message.ThrowIfLengthOutOfRange(nameof(message), 3, 1024);

        this.Code = code;
        this.Message = message;
    }

    public string Code { get; }

    public string Message { get; }
}
