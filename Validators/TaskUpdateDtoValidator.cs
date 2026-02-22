using FluentValidation;
using TaskApi.DTOs;

namespace TaskApi.Validators;

public class TaskUpdateDtoValidator : AbstractValidator<TaskUpdateDto>
{
    public TaskUpdateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.LastUpdatedBy)
            .NotEmpty().WithMessage("LastUpdatedBy is required.")
            .MaximumLength(100).WithMessage("LastUpdatedBy must not exceed 100 characters.");
    }
}
