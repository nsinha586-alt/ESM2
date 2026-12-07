
using ESM.Application.DTOs;
using FluentValidation;

namespace ESM.Application.Validators;

public class UpdateStudentValidator : AbstractValidator<UpdateStudentRequestDto>
{
    public UpdateStudentValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThan(DateTime.Today);
    }
}
