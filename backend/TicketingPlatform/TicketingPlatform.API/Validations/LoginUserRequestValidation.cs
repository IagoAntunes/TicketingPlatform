using FluentValidation;
using TicketingPlatform.Application.Requests;

namespace TicketingPlatform.API.Validations
{
    public class LoginUserRequestValidation : AbstractValidator<LoginUserRequest>
    {

        public LoginUserRequestValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }

    }
}
