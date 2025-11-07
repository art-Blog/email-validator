using EmailValidator.Models;
using EmailValidator.Services;
using EmailValidator.UnitTests.TestData;
using Xunit;

namespace EmailValidator.UnitTests;

public class EmailValidationServiceTests
{
    private readonly EmailValidationService _service = new();

    [Theory(DisplayName = "合法的 email 應為 true")]
    [MemberData(nameof(EmailSamples.ValidEmails), MemberType = typeof(EmailSamples))]
    public void Valid_email_returns_true(string email)
    {
        var result = _service.Validate(CreateRequest(email));
        Assert.True(result.IsValid);
    }

    [Theory(DisplayName = "非法 email 應為 false")]
    [MemberData(nameof(EmailSamples.InvalidEmails), MemberType = typeof(EmailSamples))]
    public void Invalid_samples_return_false(string email)
    {
        var result = _service.Validate(CreateRequest(email));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Trimmed_empty_is_invalid()
    {
        var result = _service.Validate(CreateRequest("   "));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Multiple_at_are_invalid()
    {
        var result = _service.Validate(CreateRequest("first@@example.com"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Empty_local_or_domain_invalid()
    {
        Assert.False(_service.Validate(CreateRequest("@example.com")).IsValid);
        Assert.False(_service.Validate(CreateRequest("user@" )).IsValid);
    }

    [Fact]
    public void Domain_requires_dot()
    {
        var result = _service.Validate(CreateRequest("user@example"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void White_space_invalid()
    {
        var result = _service.Validate(CreateRequest("user name@example.com"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Case_insensitive()
    {
        var result = _service.Validate(CreateRequest("USER@EXAMPLE.COM"));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Boolean_only_output()
    {
        var properties = typeof(ValidationResult).GetProperties();
        Assert.Single(properties);
        Assert.Equal(nameof(ValidationResult.IsValid), properties[0].Name);
    }

    [Fact]
    public void Symbol_whitelist()
    {
        var allowed = _service.Validate(CreateRequest("user.name+tag@example.com"));
        var forbidden = _service.Validate(CreateRequest("user!name@example.com"));

        Assert.True(allowed.IsValid);
        Assert.False(forbidden.IsValid);
    }

    private static EmailValidationRequest CreateRequest(string email) =>
        new(email, ValidationSource.Registration, DateTime.UtcNow);
}
