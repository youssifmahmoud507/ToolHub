using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Dtos.RentalDtos;

namespace ToolHub.Application.Dtos.Validators
{
    public class CreateRentalDtoValidator : AbstractValidator<CreateRentalDto>
    {
        public CreateRentalDtoValidator()
        {
            RuleFor(x => x).Must(x => x.DueDate > x.RentalDate).WithMessage("Due date must be after the rental date.");
            RuleFor(x => x.EquipmentId).GreaterThan(0).WithMessage("A valid equipment item must be selected.");
            RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("A valid customer must be selected.");
            RuleFor(x => x.RentalDate).NotEmpty().WithMessage("Rental date is required.");
            RuleFor(x => x.DueDate).NotEmpty().WithMessage("Due date is required.");
        }
    }
}
