namespace Tat.Boilerplate.CommonTest;

using System;

using Tat.Boilerplate.Common;
using Tat.Boilerplate.Common.Application.Messaging;
using Tat.Boilerplate.Common.Validation;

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
        var exception = Assert.Throws<ArgumentException>(() => GuardExtensions.AgainstDefaultEnumValue(MessageType.None, MessageType.None, "type"));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void AgainstDefaultEnumValue_ShouldNotThrow_WhenValueDiffers()
    {
        var exception = Record.Exception(() => GuardExtensions.AgainstDefaultEnumValue(MessageType.Command, MessageType.None, "type"));

        Assert.Null(exception);
    }

    [Fact]
    public void ThrowIfEqualTo_ShouldThrow_WhenValueMatchesDisallowedValue()
    {
        var exception = Assert.Throws<ArgumentException>(() => MessageType.None.ThrowIfEqualTo(MessageType.None, "type"));

        Assert.Equal("type", exception.ParamName);
    }

    [Fact]
    public void ThrowIfEqualTo_ShouldNotThrow_WhenValueDiffers()
    {
        var exception = Record.Exception(() => MessageType.Command.ThrowIfEqualTo(MessageType.None, "type"));

        Assert.Null(exception);
    }

    [Fact]
    public void ThrowIfNull_ShouldThrow_WhenValueIsNull()
    {
        object value = null;

        var exception = Assert.Throws<ArgumentNullException>(() => value.ThrowIfNull("value"));

        Assert.Equal("value", exception.ParamName);
    }
}
