using EmailValidator.Models;
using EmailValidator.Services;
using Microsoft.Extensions.Logging;

namespace EmailValidator.Cli;

public sealed class ValidateEmailCommand : ICliCommand
{
    private readonly IEmailValidationService _validationService;
    private readonly ILogger<ValidateEmailCommand> _logger;

    public ValidateEmailCommand(IEmailValidationService validationService, ILogger<ValidateEmailCommand> logger)
    {
        _validationService = validationService;
        _logger = logger;
    }

    public string Name => "validate";

    public string Description => "驗證單筆 Email 並輸出 true/false";

    public Task<int> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
    {
        var email = ParseEmail(args);
        if (string.IsNullOrWhiteSpace(email))
        {
            _logger.LogError("請使用 --email 或 -e 提供要驗證的 Email。");
            return Task.FromResult(1);
        }

        var request = new EmailValidationRequest(email, ValidationSource.Registration, DateTime.UtcNow);
        var result = _validationService.Validate(request);
        Console.Out.WriteLine(result.IsValid ? "true" : "false");
        return Task.FromResult(result.IsValid ? 0 : 2);
    }

    private static string? ParseEmail(IReadOnlyList<string> args)
    {
        for (var i = 0; i < args.Count; i++)
        {
            var current = args[i];
            if (current is "--email" or "-e")
            {
                if (i + 1 < args.Count)
                {
                    return args[i + 1];
                }

                return null;
            }
        }

        return args.Count > 0 ? args[0] : null;
    }
}
