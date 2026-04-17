namespace Tat.Boilerplate.Common.Validation;

using System;
using System.Collections.Generic;

public static class GuardExtensions
{
    public static void ThrowIfNullOrWhiteSpace(this string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
    }

    public static void ThrowIfDefault<TValue>(this TValue value, string parameterName)
    {
        if (EqualityComparer<TValue>.Default.Equals(value, default!))
        {
            throw new ArgumentException($"{parameterName} cannot be the default value.", parameterName);
        }
    }

    public static void ThrowIfLengthOutOfRange(this string value, string parameterName, int minLength, int maxLength)
    {
        value.ThrowIfNullOrWhiteSpace(parameterName);

        if (minLength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minLength), minLength, "Minimum length cannot be negative.");
        }

        if (maxLength < minLength)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength), maxLength, "Maximum length cannot be less than minimum length.");
        }

        string trimmedValue = value.Trim();

        if (trimmedValue.Length < minLength)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                $"{parameterName} must be at least {minLength} characters long.");
        }

        if (trimmedValue.Length > maxLength)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                $"{parameterName} cannot exceed {maxLength} characters.");
        }
    }

    public static void AgainstDefaultEnumValue<TEnum>(TEnum value, TEnum defaultValue, string parameterName)
    {
        if (value.Equals(defaultValue))
        {
            throw new ArgumentException($"{parameterName} cannot be the default value.", parameterName);
        }
    }

    public static void ThrowIfEqualTo<TEnum>(this TEnum value, TEnum disallowedValue, string parameterName)
        where TEnum : struct, Enum
    {
        if (EqualityComparer<TEnum>.Default.Equals(value, disallowedValue))
        {
            throw new ArgumentException($"{parameterName} cannot be {disallowedValue}.", parameterName);
        }
    }

    public static void ThrowIfNull(this object value, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);
    }
}