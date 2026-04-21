namespace Tat.Boilerplate.SharedKernelTest;

using System;

using Tat.Boilerplate.SharedKernel;

using Xunit;

public sealed class ErrorAndResultTest
{
    [Fact]
    public void ErrorNone_ShouldExposeSentinelCodeAndMessage()
    {
        Assert.Equal("Error.None", Error.None.Code);
        Assert.Equal("none", Error.None.Message);
    }

    [Fact]
    public void ErrorConstructor_ShouldSetProperties_WhenInputIsValid()
    {
        var error = new Error("sample_code", "Sample error message.");

        Assert.Equal("sample_code", error.Code);
        Assert.Equal("Sample error message.", error.Message);
    }

    [Fact]
    public void ErrorConstructor_ShouldThrow_WhenCodeIsWhitespace()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Error(" ", "Sample error message."));

        Assert.Equal("code", exception.ParamName);
    }

    [Fact]
    public void ErrorConstructor_ShouldThrow_WhenMessageIsTooShort()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Error("sample_code", "no"));

        Assert.Equal("message", exception.ParamName);
    }

    [Fact]
    public void Success_ShouldCreateSuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Same(Error.None, result.Error);
    }

    [Fact]
    public void Failure_ShouldCreateFailedResult()
    {
        var error = new Error("sample_code", "Sample error message.");

        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Failure_ShouldThrow_WhenErrorIsNull()
    {
        var exception = Assert.Throws<ArgumentException>(() => Result.Failure(null));

        Assert.Equal("error", exception.ParamName);
    }

    [Fact]
    public void SuccessGeneric_ShouldCreateSuccessfulResultWithValue()
    {
        var result = Result.Success("tat");

        Assert.True(result.IsSuccess);
        Assert.Equal("tat", result.Value);
        Assert.Same(Error.None, result.Error);
    }

    [Fact]
    public void FailureGeneric_ShouldCreateFailedResultAndBlockValueAccess()
    {
        var error = new Error("sample_code", "Sample error message.");

        var result = Result.Failure<string>(error);

        Assert.True(result.IsFailure);
        Assert.Same(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void SuccessGeneric_ShouldThrow_WhenValueIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => Result.Success(0));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void SuccessGeneric_ShouldThrow_WhenReferenceValueIsNull()
    {
        var exception = Assert.Throws<ArgumentException>(() => Result.Success<string>(null));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void FailureGeneric_ShouldThrow_WhenErrorIsNull()
    {
        var exception = Assert.Throws<ArgumentException>(() => Result.Failure<string>(null));

        Assert.Equal("error", exception.ParamName);
    }

    [Fact]
    public void ImplicitConversion_ShouldCreateSuccess_WhenValueIsNotNull()
    {
        Result<string> result = "tat";

        Assert.True(result.IsSuccess);
        Assert.Equal("tat", result.Value);
    }

    [Fact]
    public void ImplicitConversion_ShouldCreateFailure_WhenValueIsNull()
    {
        string value = null;

        Result<string> result = value;

        Assert.True(result.IsFailure);
        Assert.Same(Error.NullValue, result.Error);
    }

    [Fact]
    public void ResultConstructor_ShouldThrow_WhenSuccessHasError()
    {
        var error = new Error("sample_code", "Sample error message.");

        var exception = Assert.Throws<InvalidOperationException>(() => new TestResult(true, error));

        Assert.Equal("Successful result cannot have an error.", exception.Message);
    }

    [Fact]
    public void ResultConstructor_ShouldThrow_WhenFailureHasNoError()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => new TestResult(false, Error.None));

        Assert.Equal("Failed result must have an error.", exception.Message);
    }

    private sealed class TestResult : Result
    {
        public TestResult(bool isSuccess, Error error)
            : base(isSuccess, error)
        {
        }
    }
}
