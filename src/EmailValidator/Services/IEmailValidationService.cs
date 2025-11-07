using EmailValidator.Models;

namespace EmailValidator.Services;

public interface IEmailValidationService
{
    ValidationResult Validate(EmailValidationRequest request);
}
