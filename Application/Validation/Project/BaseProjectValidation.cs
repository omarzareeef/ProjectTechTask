using Application.Common.Constants.ValidationResponse;
using Application.DTOs.Project;
using FluentValidation;

namespace Application.Validation.Project;

public class BaseProjectValidation : AbstractValidator<BaseProjectDTO>
{
    public BaseProjectValidation()
    {
        RuleFor(l => l.Name).NotNull().NotEmpty().WithMessage(ProjectValidationResponses.NameRequired)
            .MaximumLength(50).WithMessage(ProjectValidationResponses.NameLengthExceeded);

        RuleFor(l => l.Description).NotNull().NotEmpty().WithMessage(ProjectValidationResponses.DescriptionRequired);
        RuleFor(l => l.StartDate).NotNull().WithMessage(ProjectValidationResponses.StartDateRequired);
        RuleFor(l => l.EndDate).NotNull().WithMessage(ProjectValidationResponses.EndDateRequired);
        RuleFor(l => l.Status).NotNull().WithMessage(ProjectValidationResponses.StatusRequired);
        RuleFor(l => l.Budget).NotNull().WithMessage(ProjectValidationResponses.BudgetRequired);
    }
}
