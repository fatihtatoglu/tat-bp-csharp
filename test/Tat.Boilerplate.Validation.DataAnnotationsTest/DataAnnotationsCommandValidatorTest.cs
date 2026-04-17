namespace Tat.Boilerplate.Validation.DataAnnotationsTest;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

using Tat.Boilerplate.Common.Application.Messaging;
using Tat.Boilerplate.Test;
using Tat.Boilerplate.Validation.DataAnnotations;

using Xunit;

public sealed class DataAnnotationsCommandValidatorTest : BaseTest
{
    private readonly DataAnnotationsCommandValidator<TestCommand> validator = new DataAnnotationsCommandValidator<TestCommand>();

    [Fact]
    public async Task ValidateAsync_ShouldReturnError_WhenCommandIsNull()
    {
        // Arrange
        TestCommand command = null;

        // Act
        var result = await this.validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Single(result);
        Assert.Contains("Command cannot be null.", result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnNoErrors_WhenCommandIsValid()
    {
        // Arrange
        var command = new TestCommand
        {
            Name = "Tat",
            Quantity = 5,
        };

        // Act
        var result = await this.validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldReturnErrors_WhenCommandIsInvalid()
    {
        // Arrange
        var command = new TestCommand
        {
            Name = string.Empty,
            Quantity = 0,
        };

        // Act
        var result = await this.validator.ValidateAsync(command, this.GetCancellationToken());

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains("Name is required.", result);
        Assert.Contains("Quantity must be between 1 and 10.", result);
    }

    [Fact]
    public async Task ValidateAsync_ShouldThrow_WhenCancellationRequested()
    {
        // Arrange
        var command = new TestCommand
        {
            Name = "Tat",
            Quantity = 5,
        };

        // Act
        Task ActAsync() => this.validator.ValidateAsync(command, this.GetCancellationToken(shouldCancel: true));

        // Assert
        await Assert.ThrowsAsync<OperationCanceledException>(ActAsync);
    }

    [Fact]
    public async Task ValidateAsync_ShouldIgnoreBlankValidationMessages()
    {
        var validator = new DataAnnotationsCommandValidator<BlankMessageCommand>();
        var command = new BlankMessageCommand();

        var result = await validator.ValidateAsync(command, this.GetCancellationToken());

        Assert.Single(result);
        Assert.Contains("Command is invalid.", result);
    }

    private sealed class TestCommand : Command
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; init; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Quantity must be between 1 and 10.")]
        public int Quantity { get; init; }
    }

    private sealed class BlankMessageCommand : Command, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            yield return new ValidationResult(" ");
            yield return new ValidationResult("Command is invalid.");
        }
    }
}
