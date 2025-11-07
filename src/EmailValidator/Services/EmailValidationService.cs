using System.Globalization;
using EmailValidator.Models;

namespace EmailValidator.Services;

public sealed class EmailValidationService : IEmailValidationService
{
    private static readonly HashSet<char> AllowedLocalSymbols = new(new[] {'+', '.', '-', '_'});

    public ValidationResult Validate(EmailValidationRequest request)
    {
        var normalized = (request.RawInput ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return new ValidationResult(false);
        }

        if (ContainsWhitespaceOrControl(normalized))
        {
            return new ValidationResult(false);
        }

        var parts = normalized.Split('@');
        if (parts.Length != 2)
        {
            return new ValidationResult(false);
        }

        var localPart = parts[0];
        var domainPart = parts[1];

        if (localPart.Length == 0 || domainPart.Length == 0)
        {
            return new ValidationResult(false);
        }

        if (!IsLocalPartValid(localPart) || !IsDomainValid(domainPart))
        {
            return new ValidationResult(false);
        }

        return new ValidationResult(true);
    }

    private static bool ContainsWhitespaceOrControl(string value)
    {
        foreach (var ch in value)
        {
            if (char.IsWhiteSpace(ch) || char.IsControl(ch))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsLocalPartValid(string localPart)
    {
        foreach (var ch in localPart)
        {
            if (char.IsLetterOrDigit(ch))
            {
                continue;
            }

            if (AllowedLocalSymbols.Contains(ch))
            {
                continue;
            }

            return false;
        }

        return true;
    }

    private static bool IsDomainValid(string domainPart)
    {
        if (!domainPart.Contains('.', StringComparison.Ordinal))
        {
            return false;
        }

        if (domainPart.StartsWith('.') || domainPart.EndsWith('.'))
        {
            return false;
        }

        // Validate each label
        var labels = domainPart.Split('.');
        foreach (var label in labels)
        {
            if (label.Length == 0)
            {
                return false;
            }

            foreach (var ch in label)
            {
                if (char.IsLetterOrDigit(ch) || ch == '-')
                {
                    continue;
                }

                return false;
            }
        }

        return true;
    }
}
