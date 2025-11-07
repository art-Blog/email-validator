using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Xunit;

namespace EmailValidator.IntegrationTests;

public class SingleValidationCliTests
{
    [Fact]
    public async Task Validate_command_returns_true_for_valid_email()
    {
        var (exitCode, stdout) = await RunCliAsync("validate", "--email", "user@example.com");
        Assert.Equal(0, exitCode);
        Assert.Contains("true", stdout.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Validate_command_returns_false_for_invalid_email()
    {
        var (exitCode, stdout) = await RunCliAsync("validate", "--email", "invalid");
        Assert.Equal(2, exitCode);
        Assert.True(string.Equals("false", stdout.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Rules_command_lists_all_definitions()
    {
        var (_, stdout) = await RunCliAsync("rules");
        var lines = stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.True(lines.Length >= 10);
        Assert.Contains(lines, line => line.Contains("FR-001", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(lines, line => line.Contains("FR-010", StringComparison.OrdinalIgnoreCase));
    }

    private static async Task<(int ExitCode, string StdOut)> RunCliAsync(params string[] cliArgs)
    {
        var projectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "EmailValidator", "EmailValidator.csproj"));
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add("run");
        startInfo.ArgumentList.Add("--project");
        startInfo.ArgumentList.Add(projectPath);
        startInfo.ArgumentList.Add("--");
        foreach (var arg in cliArgs)
        {
            startInfo.ArgumentList.Add(arg);
        }

        using var process = Process.Start(startInfo)!;
        var output = await process.StandardOutput.ReadToEndAsync();
        await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        return (process.ExitCode, output);
    }
}
