#pragma warning disable SA1200 // Using directives should be placed correctly
using FluentValidation;
#pragma warning restore SA1200 // Using directives should be placed correctly

namespace Tat.Boilerplate.Validation.FluentValidationTest;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Common.Application.Messaging;
using Tat.Boilerplate.Test;
using Tat.Boilerplate.Validation.FluentValidation;

using Xunit;

public sealed class FluentValidationCommandValidatorTest : BaseTest
{
    [Fact]
    public void Constructor_ShouldThrow_WhenValidatorIsNull()
    {
        // Assert
        var exception = Assert.Throws<ArgumentException>(() => new FluentValidationCommandValidator<TestCommand>(null));
        Assert.Equal("validator", exception.ParamName);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnError_WhenCommandIsNull()
    {
        // Arrange
        var validator = new FluentValidationCommandValidator<TestCommand>(new TestCommandValidator());
        TestCommand command = null;

        // Act
        var result = await validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Single(result);
        Assert.Contains("Command cannot be null.", result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnNoErrors_WhenCommandIsValid()
    {
        // Arrange
        var validator = new FluentValidationCommandValidator<TestCommand>(new TestCommandValidator());
        var command = new TestCommand
        {
            Name = "Tat",
            Quantity = 5,
        };

        // Act
        var result = await validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnDistinctErrors_WhenValidationFails()
    {
        // Arrange
        var validator = new FluentValidationCommandValidator<TestCommand>(new DuplicateMessageValidator());
        var command = new TestCommand
        {
            Name = string.Empty,
            Quantity = 0,
        };

        // Act
        var result = await validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Single(result);
        Assert.Contains("Command is invalid.", result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldIgnoreBlankValidationMessages()
    {
        var validator = new FluentValidationCommandValidator<TestCommand>(new BlankMessageValidator());
        var command = new TestCommand
        {
            Name = string.Empty,
            Quantity = 0,
        };

        var result = await validator.ValidateAsync(command, this.GetCancellationToken());

        Assert.Single(result);
        Assert.Contains("Command is invalid.", result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldThrow_WhenCancellationRequested()
    {
        // Arrange
        var validator = new FluentValidationCommandValidator<TestCommand>(new TestCommandValidator());
        var command = new TestCommand
        {
            Name = "Tat",
            Quantity = 5,
        };

        // Act
        Task ActAsync() => validator.ValidateAsync(command, this.GetCancellationToken(shouldCancel: true));

        // Assert
        await Assert.ThrowsAsync<OperationCanceledException>(ActAsync);
    }

    [Fact]
    public async Task ValidateAsync_ShouldPassCancellationTokenToInnerValidator()
    {
        var innerValidator = new CancellationTrackingValidator();
        var validator = new FluentValidationCommandValidator<TestCommand>(innerValidator);
        var command = new TestCommand
        {
            Name = "Tat",
            Quantity = 5,
        };
        using var source = new CancellationTokenSource();

        await validator.ValidateAsync(command, source.Token);

        Assert.Equal(source.Token, innerValidator.ReceivedCancellationToken);
    }

    private sealed class TestCommand : Command
    {
        public string Name { get; init; } = string.Empty;

        public int Quantity { get; init; }
    }

    private sealed class TestCommandValidator : AbstractValidator<TestCommand>
    {
        public TestCommandValidator()
        {
            this.RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage("Name is required.");

            this.RuleFor(command => command.Quantity)
                .InclusiveBetween(1, 10)
                .WithMessage("Quantity must be between 1 and 10.");
        }
    }

    private sealed class DuplicateMessageValidator : AbstractValidator<TestCommand>
    {
        public DuplicateMessageValidator()
        {
            this.RuleFor(command => command)
                .Custom((_, context) => context.AddFailure("Command is invalid."));

            this.RuleFor(command => command)
                .Custom((_, context) => context.AddFailure("Command is invalid."));
        }
    }

    private sealed class BlankMessageValidator : AbstractValidator<TestCommand>
    {
        public BlankMessageValidator()
        {
            this.RuleFor(command => command)
                .Custom((_, context) => context.AddFailure(" "));

            this.RuleFor(command => command)
                .Custom((_, context) => context.AddFailure("Command is invalid."));
        }
    }

    private sealed class CancellationTrackingValidator : AbstractValidator<TestCommand>
    {
        public CancellationToken ReceivedCancellationToken { get; private set; }

        public override Task<global::FluentValidation.Results.ValidationResult> ValidateAsync(
            ValidationContext<TestCommand> context,
            CancellationToken cancellation = default)
        {
            this.ReceivedCancellationToken = cancellation;
            return base.ValidateAsync(context, cancellation);
        }
    }
}
