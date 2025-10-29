
using Application.Common.Constants.ValidationResponse;
using Application.DTOs.Project;
using FluentValidation;

namespace Application.Validation.Project;

public class UpdateProjectValidation : AbstractValidator<UpdateProjectDTO>
{
    public UpdateProjectValidation()
    {
        Include(new BaseProjectValidation());

        RuleFor(l => l.Id).NotNull().WithMessage(ProjectValidationResponses.IdRequired);
    }
}
