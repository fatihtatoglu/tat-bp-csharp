namespace Tat.Boilerplate.ApplicationTest;

using System;

using Tat.Boilerplate.Application.Caching;

using Xunit;

public sealed class CachingTest
{
    [Theory]
    [InlineData(null, "key")]
    [InlineData(" ", "key")]
    public void CacheEntry_ShouldThrow_WhenKeyIsInvalid(string key, string expectedParameterName)
    {
        var exception = Record.Exception(() => new CacheEntry<string>(key, "value", DateTime.UtcNow));
        var argumentException = Assert.IsAssignableFrom<ArgumentException>(exception);

        Assert.Equal(expectedParameterName, argumentException.ParamName);
    }

    [Fact]
    public void CacheEntry_ShouldThrow_WhenCreatedOnIsDefault()
    {
        var exception = Assert.Throws<ArgumentException>(() => new CacheEntry<string>("users:1", "value", default));

        Assert.Equal("createdOn", exception.ParamName);
    }

    [Fact]
    public void CacheEntry_ShouldThrow_WhenExpirationIsEarlierThanCreation()
    {
        var createdOn = DateTime.UtcNow;
        var expiresOn = createdOn.AddSeconds(-1);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new CacheEntry<string>("users:1", "value", createdOn, expiresOn));

        Assert.Equal("expiresOn", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CacheEntryOptions_ShouldThrow_WhenExpirationIsNotPositive(int seconds)
    {
        var expiration = TimeSpan.FromSeconds(seconds);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new CacheEntryOptions(expiration));

        Assert.Equal("absoluteExpirationRelativeToNow", exception.ParamName);
    }

    [Fact]
    public void CacheEntryOptions_ShouldUseEmptyTags_WhenTagsAreNull()
    {
        var options = new CacheEntryOptions(TimeSpan.FromMinutes(5), null);

        Assert.Empty(options.Tags);
    }

    [Fact]
    public void CacheEntryOptions_ShouldSnapshotTags()
    {
        var tags = new[] { "users", "profiles" };
        var options = new CacheEntryOptions(TimeSpan.FromMinutes(5), tags);

        tags[0] = "changed";

        Assert.Equal(new[] { "users", "profiles" }, options.Tags);
    }

    [Fact]
    public void CacheInvalidation_ShouldThrow_WhenTypeIsNone()
    {
        var exception = Assert.Throws<ArgumentException>(() => new CacheInvalidation(CacheInvalidationType.None));

        Assert.Equal("type", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void CacheInvalidation_ShouldThrow_WhenValueIsMissingForSpecificInvalidation(string value)
    {
        var exception = Assert.Throws<ArgumentException>(() => new CacheInvalidation(CacheInvalidationType.Key, value));

        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void CacheInvalidation_ShouldNormalizeOptionalValues_WhenTypeIsAll()
    {
        var invalidation = new CacheInvalidation(CacheInvalidationType.All, " ", " ");

        Assert.Equal(CacheInvalidationType.All, invalidation.Type);
        Assert.Equal(string.Empty, invalidation.Value);
        Assert.Equal(string.Empty, invalidation.Reason);
    }
}
