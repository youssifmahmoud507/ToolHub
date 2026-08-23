using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Dtos.CustomerDtos;

namespace ToolHub.Application.Dtos.Validators
{
    public class CreateCustomerDtoValidator : AbstractValidator<CreateCustomerDto>
    {
        public CreateCustomerDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Name is required.").MaximumLength(150).WithMessage("Customer Name cannot exceed 150 characters.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.").EmailAddress().WithMessage("Invalid email format.").MaximumLength(250).WithMessage("Email cannot exceed 250 characters.");
            RuleFor(x => x.PhoneNumber).MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters.");
            RuleFor(x => x.Address).MaximumLength(300).WithMessage("Address cannot exceed 300 characters.");
        }
    }
}
