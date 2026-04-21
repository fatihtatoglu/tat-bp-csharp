namespace Tat.Boilerplate.SharedKernel.Validation;

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class GuardExtensions
{
    public static void AgainstNullOrWhiteSpace(this string value, string parameterName)
    {
        value.ThrowIfNullOrWhiteSpace(parameterName);
    }

    public static void AgainstDefault<TValue>(this TValue value, string parameterName)
    {
        value.ThrowIfDefault(parameterName);
    }

    public static void AgainstNull(this object value, string parameterName)
    {
        value.ThrowIfNull(parameterName);
    }

    public static void ThrowIfNullOrWhiteSpace(this string value, string parameterName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        if (value.Trim().Length == 0)
        {
            throw new ArgumentException($"{parameterName} cannot be null or white space.", parameterName);
        }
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

    public static void AgainstInvalidTextLength(this string value, string parameterName, int minLength, int maxLength)
    {
        value.ThrowIfLengthOutOfRange(parameterName, minLength, maxLength);
    }

    public static void AgainstInvalidTextLength(this string value, string parameterName, int length)
    {
        value.ThrowIfNullOrWhiteSpace(parameterName);

        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), length, "Length cannot be negative.");
        }

        string trimmedValue = value.Trim();
        if (trimmedValue.Length != length)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                $"For {parameterName}, the value must be {length} characters long.");
        }
    }

    public static void AgainstInvalidFormat(this string value, string ruleName, string pattern, string parameterName, string message)
    {
        ruleName.ThrowIfNullOrWhiteSpace(nameof(ruleName));
        value.ThrowIfNullOrWhiteSpace(parameterName);
        pattern.ThrowIfNullOrWhiteSpace(nameof(pattern));
        parameterName.ThrowIfNullOrWhiteSpace(nameof(parameterName));
        message.ThrowIfNullOrWhiteSpace(nameof(message));

        var regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
        if (!regex.IsMatch(value))
        {
            throw new ArgumentException(message, parameterName);
        }
    }

    public static void AgainstConditionalNull(this object value, string ruleName, bool expression, string parameterName, string message)
    {
        ruleName.ThrowIfNullOrWhiteSpace(nameof(ruleName));
        parameterName.ThrowIfNullOrWhiteSpace(nameof(parameterName));
        message.ThrowIfNullOrWhiteSpace(nameof(message));

        if (expression && value == null)
        {
            throw new ArgumentNullException(parameterName, message);
        }
    }

    public static void AgainstInvalidDateTimeRange(this DateTime startDate, DateTime endDate, string startDateParamName, string endDateParamName)
    {
        startDateParamName.ThrowIfNullOrWhiteSpace(nameof(startDateParamName));
        endDateParamName.ThrowIfNullOrWhiteSpace(nameof(endDateParamName));

        if (endDate < startDate)
        {
            throw new ArgumentOutOfRangeException(
                $"{startDateParamName},{endDateParamName}",
                endDate,
                "End date cannot be earlier than start datetime.");
        }
    }

    public static void AgainstInvalidDateRange(this DateOnly startDate, DateOnly endDate, string startDateParamName, string endDateParamName)
    {
        startDateParamName.ThrowIfNullOrWhiteSpace(nameof(startDateParamName));
        endDateParamName.ThrowIfNullOrWhiteSpace(nameof(endDateParamName));

        if (endDate < startDate)
        {
            throw new ArgumentOutOfRangeException(
                $"{startDateParamName},{endDateParamName}",
                endDate,
                "End date cannot be earlier than start date.");
        }
    }

    public static void AgainstInvalidIPv4(this string value, string parameterName)
    {
        const string ruleName = "IPv4_Format";
        const string ipv4Pattern = @"^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

        var message = $"The {parameterName} must be in IPv4 format.";

        value.AgainstInvalidFormat(ruleName, ipv4Pattern, parameterName, message);
    }

    public static void ThrowIfNull(this object value, string parameterName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(parameterName);
        }
    }
}
