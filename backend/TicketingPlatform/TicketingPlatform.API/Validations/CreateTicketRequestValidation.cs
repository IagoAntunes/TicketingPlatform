using FluentValidation;
using TicketingPlatform.Application.Requests;

namespace TicketingPlatform.API.Validations
{
    public class CreateTicketRequestValidation : AbstractValidator<CreateTicketRequest>
    {

        public CreateTicketRequestValidation()
        {
            
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");
            RuleFor(x => x.ServiceCategoryId)
                .NotEmpty().WithMessage("Service Category ID is required.");
        }

    }
}
