using FluentValidation;

namespace WebApi.Area.User.Contract;

public record RegisterRequest
{
    public required string Account { get; init; }
    public required string Password { get; init; }
    public required string UserName { get; init; }
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Account).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(200);
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(100);
    }
}
