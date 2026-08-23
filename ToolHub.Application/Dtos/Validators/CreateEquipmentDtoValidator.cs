using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Dtos.EquipmentDtos;

namespace ToolHub.Application.Dtos.Validators
{
    public class CreateEquipmentDtoValidator : AbstractValidator<CreateEquipmentDto>
    {
        public CreateEquipmentDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.").MaximumLength(150).WithMessage("Equipment Name cannot exceed 100 characters.");
            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("A valid category must be selected."); 
            RuleFor(x => x.DailyRate).GreaterThan(0).WithMessage("Daily rate must be a positive value.");
        }
    }
}
