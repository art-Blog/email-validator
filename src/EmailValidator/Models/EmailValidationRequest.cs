namespace EmailValidator.Models;

public sealed record EmailValidationRequest(
    string RawInput,
    ValidationSource Source,
    DateTime TimestampUtc
);

public enum ValidationSource
{
    Registration = 0,
    Audit = 1
}
