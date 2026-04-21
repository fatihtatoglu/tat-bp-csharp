namespace Tat.Boilerplate.InfrastructureTest;

using System;
using System.Threading;
using System.Threading.Tasks;

using Tat.Boilerplate.Application.Auditing;
using Tat.Boilerplate.Infrastructure.Auditing;

using Xunit;

public sealed class AuditingTest
{
    [Fact]
    public void AuditEntry_ShouldInitializeAuditInformation()
    {
        var before = DateTime.UtcNow;

        var entry = new AuditEntry("fatih", AuditActions.Updated, "User", "42", "Changed display name.");

        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal("fatih", entry.ActorId);
        Assert.Equal(AuditActions.Updated, entry.Action);
        Assert.Equal("User", entry.TargetType);
        Assert.Equal("42", entry.TargetId);
        Assert.Equal("Changed display name.", entry.Details);
        Assert.InRange(entry.OccurredOn, before, after);
    }

    [Fact]
    public void AuditEntry_ShouldUseEmptyDetails_WhenDetailsIsNull()
    {
        var entry = new AuditEntry("fatih", AuditActions.Created, "Order", "1001", null);

        Assert.Equal(string.Empty, entry.Details);
    }

    [Fact]
    public void AuditEntry_ShouldSupportAccessAudit()
    {
        var entry = new AuditEntry("fatih", AuditActions.Accessed, "Customer", "555", "Viewed customer profile.");

        Assert.Equal("fatih", entry.ActorId);
        Assert.Equal(AuditActions.Accessed, entry.Action);
        Assert.Equal("Customer", entry.TargetType);
        Assert.Equal("555", entry.TargetId);
        Assert.Equal("Viewed customer profile.", entry.Details);
    }

    [Theory]
    [InlineData(null, "updated", "User", "42", "actorId")]
    [InlineData("fatih", null, "User", "42", "action")]
    [InlineData("fatih", "updated", null, "42", "targetType")]
    [InlineData("fatih", "updated", "User", null, "targetId")]
    public void AuditEntry_ShouldThrowArgumentNullException_WhenRequiredValuesAreNull(
        string actorId,
        string action,
        string targetType,
        string targetId,
        string expectedParameterName)
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new AuditEntry(actorId, action, targetType, targetId));

        Assert.Equal(expectedParameterName, exception.ParamName);
    }

    [Theory]
    [InlineData(" ", "updated", "User", "42", "actorId")]
    [InlineData("fatih", " ", "User", "42", "action")]
    [InlineData("fatih", "updated", " ", "42", "targetType")]
    [InlineData("fatih", "updated", "User", " ", "targetId")]
    public void AuditEntry_ShouldThrowArgumentException_WhenRequiredValuesAreWhiteSpace(
        string actorId,
        string action,
        string targetType,
        string targetId,
        string expectedParameterName)
    {
        var exception = Assert.Throws<ArgumentException>(() => new AuditEntry(actorId, action, targetType, targetId));

        Assert.Equal(expectedParameterName, exception.ParamName);
    }

    [Fact]
    public async Task NoOpAuditWriter_ShouldComplete_WhenEntryIsValid()
    {
        var writer = new NoOpAuditWriter();
        var entry = new AuditEntry("fatih", AuditActions.Deleted, "User", "42");

        await writer.WriteAsync(entry, CancellationToken.None);
    }

    [Fact]
    public async Task NoOpAuditWriter_ShouldThrow_WhenEntryIsNull()
    {
        var writer = new NoOpAuditWriter();

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null, CancellationToken.None));

        Assert.Equal("entry", exception.ParamName);
    }
}
