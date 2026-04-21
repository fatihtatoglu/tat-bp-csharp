namespace Tat.Boilerplate.SharedKernelTest;

using System;

using Tat.Boilerplate.SharedKernel;
using Tat.Boilerplate.SharedKernel.Validation;

using Xunit;

public sealed class GuardAndCollectionExtensionsTest
{
    [Fact]
    public void CombineHashCode_ShouldTreatStringValuesCaseInsensitively()
    {
        var lowerCaseHash = new object[] { "tat", 42, null }.CombineHashCode();
        var upperCaseHash = new object[] { "TAT", 42, null }.CombineHashCode();

        Assert.Equal(lowerCaseHash, upperCaseHash);
    }

    [Fact]
    public void ThrowIfNullOrWhiteSpace_ShouldThrow_WhenValueIsWhitespace()
    {
        var exception = Assert.Throws<ArgumentException>(() => " ".ThrowIfNullOrWhiteSpace("name"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void ThrowIfDefault_ShouldThrow_WhenValueIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => 0.ThrowIfDefault("count"));

        Assert.Equal("count", exception.ParamName);
    }

    [Fact]
    public void ThrowIfDefault_ShouldNotThrow_WhenValueIsNotDefault()
    {
        var exception = Record.Exception(() => 1.ThrowIfDefault("count"));

        Assert.Null(exception);
    }

    [Fact]
    public void ThrowIfLengthOutOfRange_ShouldThrow_WhenMinimumLengthIsNegative()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "tat".ThrowIfLengthOutOfRange("value", -1, 10));

        Assert.Equal("minLength", exception.ParamName);
    }

    [Fact]
    public void ThrowIfLengthOutOfRange_ShouldThrow_WhenMaximumLengthIsLessThanMinimumLength()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "tat".ThrowIfLengthOutOfRange("value", 5, 4));

        Assert.Equal("maxLength", exception.ParamName);
    }

    [Fact]
    public void ThrowIfLengthOutOfRange_ShouldThrow_WhenTrimmedValueIsTooShort()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "  ta ".ThrowIfLengthOutOfRange("value", 3, 10));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void ThrowIfLengthOutOfRange_ShouldThrow_WhenTrimmedValueIsTooLong()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "  tattoo  ".ThrowIfLengthOutOfRange("value", 1, 3));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void ThrowIfLengthOutOfRange_ShouldNotThrow_WhenTrimmedValueIsWithinRange()
    {
        var exception = Record.Exception(() => "  tat  ".ThrowIfLengthOutOfRange("value", 3, 5));

        Assert.Null(exception);
    }

    [Fact]
    public void AgainstDefaultEnumValue_ShouldThrow_WhenValueMatchesDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => GuardExtensions.AgainstDefaultEnumValue(TestStatus.None, TestStatus.None, "type"));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void AgainstDefaultEnumValue_ShouldNotThrow_WhenValueDiffers()
    {
        var exception = Record.Exception(() => GuardExtensions.AgainstDefaultEnumValue(TestStatus.Active, TestStatus.None, "type"));

        Assert.Null(exception);
    }

    [Fact]
    public void ThrowIfEqualTo_ShouldThrow_WhenValueMatchesDisallowedValue()
    {
        var exception = Assert.Throws<ArgumentException>(() => TestStatus.None.ThrowIfEqualTo(TestStatus.None, "type"));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void ThrowIfEqualTo_ShouldNotThrow_WhenValueDiffers()
    {
        var exception = Record.Exception(() => TestStatus.Active.ThrowIfEqualTo(TestStatus.None, "type"));

        Assert.Null(exception);
    }

    [Fact]
    public void ThrowIfNull_ShouldThrow_WhenValueIsNull()
    {
        object value = null;

        var exception = Assert.Throws<ArgumentNullException>(() => value.ThrowIfNull("value"));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void GuardAgainstNullOrWhiteSpace_ShouldThrow_WhenValueIsWhitespace()
    {
        var exception = Assert.Throws<ArgumentException>(() => " ".AgainstNullOrWhiteSpace("name"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void GuardAgainstDefault_ShouldThrow_WhenValueIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => 0.AgainstDefault("count"));

        Assert.Equal("count", exception.ParamName);
    }

    [Fact]
    public void GuardAgainstNull_ShouldThrow_WhenValueIsNull()
    {
        object value = null;

        var exception = Assert.Throws<ArgumentNullException>(() => value.AgainstNull("value"));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void GuardAgainstDefaultEnumValue_ShouldThrow_WhenValueMatchesDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => GuardExtensions.AgainstDefaultEnumValue(TestStatus.None, TestStatus.None, "type"));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void AgainstInvalidTextLength_ShouldThrow_WhenValueIsTooShort()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "ab".AgainstInvalidTextLength("name", 3, 10));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("ab", exception.ActualValue);
    }

    [Fact]
    public void AgainstInvalidTextLength_ShouldThrow_WhenValueIsTooLong()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "tattoo".AgainstInvalidTextLength("name", 1, 3));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("tattoo", exception.ActualValue);
    }

    [Fact]
    public void AgainstInvalidTextLength_ShouldThrow_WhenValueDoesNotMatchExactLength()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => "123".AgainstInvalidTextLength("code", 4));

        Assert.Equal("code", exception.ParamName);
        Assert.Equal("123", exception.ActualValue);
    }

    [Fact]
    public void AgainstInvalidFormat_ShouldThrow_WhenValueDoesNotMatchPattern()
    {
        var exception = Assert.Throws<ArgumentException>(() => "abc".AgainstInvalidFormat("OnlyDigits", "^[0-9]+$", "code", "Code must contain digits."));

        Assert.Equal("code", exception.ParamName);
        Assert.Contains("Code must contain digits.", exception.Message);
    }

    [Fact]
    public void AgainstConditionalNull_ShouldThrow_WhenExpressionIsTrueAndValueIsNull()
    {
        object value = null;

        var exception = Assert.Throws<ArgumentNullException>(() => value.AgainstConditionalNull("RequiredWhenActive", true, "description", "Description is required."));

        Assert.Equal("description", exception.ParamName);
    }

    [Fact]
    public void AgainstConditionalNull_ShouldNotThrow_WhenExpressionIsFalseAndValueIsNull()
    {
        object value = null;

        var exception = Record.Exception(() => value.AgainstConditionalNull("RequiredWhenActive", false, "description", "Description is required."));

        Assert.Null(exception);
    }

    [Fact]
    public void AgainstInvalidDateTimeRange_ShouldThrow_WhenEndDateIsEarlierThanStartDate()
    {
        var startDate = new DateTime(2026, 4, 21, 12, 0, 0);
        var endDate = new DateTime(2026, 4, 20, 12, 0, 0);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => startDate.AgainstInvalidDateTimeRange(endDate, "startDate", "endDate"));

        Assert.Equal("startDate,endDate", exception.ParamName);
        Assert.Equal(endDate, exception.ActualValue);
    }

    [Fact]
    public void AgainstInvalidDateRange_ShouldThrow_WhenEndDateIsEarlierThanStartDate()
    {
        var startDate = new DateOnly(2026, 4, 21);
        var endDate = new DateOnly(2026, 4, 20);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => startDate.AgainstInvalidDateRange(endDate, "startDate", "endDate"));

        Assert.Equal("startDate,endDate", exception.ParamName);
        Assert.Equal(endDate, exception.ActualValue);
    }

    [Fact]
    public void AgainstInvalidIPv4_ShouldThrow_WhenValueIsNotIPv4()
    {
        var exception = Assert.Throws<ArgumentException>(() => "999.1.1.1".AgainstInvalidIPv4("ipAddress"));

        Assert.Equal("ipAddress", exception.ParamName);
    }

    [Fact]
    public void AgainstInvalidIPv4_ShouldNotThrow_WhenValueIsIPv4()
    {
        var exception = Record.Exception(() => "192.168.1.1".AgainstInvalidIPv4("ipAddress"));

        Assert.Null(exception);
    }

    private enum TestStatus
    {
        None = 0,
        Active = 1,
    }
}
