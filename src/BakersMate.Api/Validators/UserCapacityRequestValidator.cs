using BakersMate.Domain.DTOs;
using FluentValidation;

namespace BakersMate.Api.Validators;

public class UserCapacityRequestValidator : AbstractValidator<UserCapacityRequest>
{
    private static readonly string[] ValidDays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

    public UserCapacityRequestValidator()
    {
        RuleFor(x => x.WorkingDays)
            .NotEmpty().WithMessage("Working days are required")
            .Must(days => days != null && days.Count > 0).WithMessage("At least one working day must be selected")
            .Must(days => days.All(day => ValidDays.Contains(day))).WithMessage("Working days must contain only valid day codes (Mon, Tue, Wed, Thu, Fri, Sat, Sun)");

        RuleFor(x => x.WorkingHoursStart)
            .NotEmpty().WithMessage("Working hours start time is required")
            .Matches(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Working hours start must be in HH:mm format (00:00-23:59)");

        RuleFor(x => x.WorkingHoursEnd)
            .NotEmpty().WithMessage("Working hours end time is required")
            .Matches(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Working hours end must be in HH:mm format (00:00-23:59)");

        RuleFor(x => x.MaxActiveWorkHoursPerDay)
            .GreaterThan(0).WithMessage("Maximum active work hours must be greater than 0")
            .LessThanOrEqualTo(24).WithMessage("Maximum active work hours cannot exceed 24 hours");

        RuleFor(x => x.NumberOfOvens)
            .GreaterThanOrEqualTo(1).WithMessage("Number of ovens must be at least 1");

        RuleFor(x => x.OvenCapacity)
            .GreaterThanOrEqualTo(1).WithMessage("Oven capacity must be at least 1");

        RuleFor(x => x.NumberOfMixingBowls)
            .GreaterThanOrEqualTo(1).WithMessage("Number of mixing bowls must be at least 1");

        RuleFor(x => x.NumberOfProofingBaskets)
            .GreaterThanOrEqualTo(1).WithMessage("Number of proofing baskets must be at least 1");
    }
}
