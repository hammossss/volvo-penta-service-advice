using ServiceAdvice.Api.Services;

namespace ServiceAdvice.UnitTests;

public sealed class PasswordServiceTests
{
    private readonly PasswordService _passwords = new();

    [Fact]
    public void Hash_DoesNotStorePlainTextPassword()
    {
        var hash = _passwords.Hash("Demo123!");
        Assert.NotEqual("Demo123!", hash);
        Assert.DoesNotContain("Demo123!", hash);
    }

    [Fact]
    public void Verify_AcceptsCorrectPassword()
    {
        var hash = _passwords.Hash("Demo123!");
        Assert.True(_passwords.Verify("Demo123!", hash));
    }

    [Fact]
    public void Verify_RejectsWrongPassword()
    {
        var hash = _passwords.Hash("Demo123!");
        Assert.False(_passwords.Verify("FelLosenord!", hash));
    }
}
