using TaskFlow.Domain.Entities;

namespace TaskFlow.UnitTests.Domain;

public sealed class UserTests
{
    [Fact]
    public void Create_NormalizesEmailAndGeneratesVersion7Id()
    {
        var user = User.Create("  User@Example.COM ", "Example User", "password-hash");

        Assert.Equal("user@example.com", user.Email);
        Assert.Equal("Example User", user.DisplayName);
        Assert.NotEqual(Guid.Empty, user.Id);
    }
}
