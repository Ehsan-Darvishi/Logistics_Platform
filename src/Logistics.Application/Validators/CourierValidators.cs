using FluentValidation;
using Logistics.Application.DTOs.Couriers;

namespace Logistics.Application.Validators;

public class CreateCourierRequestValidator : AbstractValidator<CreateCourierRequest>
{
    public CreateCourierRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
    }
}

public class UpdateCourierLocationRequestValidator : AbstractValidator<UpdateCourierLocationRequest>
{
    public UpdateCourierLocationRequestValidator()
    {
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
    }
}

public class UpdateCourierStatusRequestValidator : AbstractValidator<UpdateCourierStatusRequest>
{
    public UpdateCourierStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
