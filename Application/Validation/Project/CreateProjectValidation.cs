using Application.DTOs.Project;
using FluentValidation;

namespace Application.Validation.Project;

public class CreateProjectValidation : AbstractValidator<CreateProjectDTO>
{
    public CreateProjectValidation()
    {
        Include(new BaseProjectValidation());
    }
}
