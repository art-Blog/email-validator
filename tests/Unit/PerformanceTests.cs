using System.Diagnostics;
using EmailValidator.Models;
using EmailValidator.Services;
using Xunit;

namespace EmailValidator.UnitTests;

public class PerformanceTests
{
    private readonly EmailValidationService _service = new();

    [Fact]
    public void Single_validation_completes_under_100ms()
    {
        const int iterations = 1000;
        var sw = Stopwatch.StartNew();
        for (var i = 0; i < iterations; i++)
        {
            _service.Validate(new EmailValidationRequest($"user{i}@example.com", ValidationSource.Registration, DateTime.UtcNow));
        }

        sw.Stop();
        var averageMs = sw.Elapsed.TotalMilliseconds / iterations;
        Assert.True(averageMs < 1, $"Average per validation expected <1ms (<100ms goal), actual {averageMs:F3}ms");
    }
}
