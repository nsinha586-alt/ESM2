
using ESM.Application.DTOs;
using FluentValidation;

namespace ESM.Application.Validators;

public class CreateStudentValidator : AbstractValidator<CreateStudentRequestDto>
{
    public CreateStudentValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThan(DateTime.Today);
    }
}
