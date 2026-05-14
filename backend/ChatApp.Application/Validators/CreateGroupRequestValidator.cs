using ChatApp.Application.DTOs.Groups;
using FluentValidation;

namespace ChatApp.Application.Validators;

public class CreateGroupRequestValidator : AbstractValidator<CreateGroupRequest>
{
    public CreateGroupRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Group name is required")
            .MinimumLength(1).WithMessage("Group name must have at least 1 character")
            .MaximumLength(100).WithMessage("Group name must not exceed 100 characters");

        RuleFor(x => x.MemberIds)
            .NotEmpty().WithMessage("At least one member is required");
    }
}
