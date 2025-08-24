using BusinessLogicLayer.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(p => p.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");
       RuleFor(p => p.ProductId)
            .NotEmpty().WithMessage("Product ID is required.");
        RuleFor(p => p.Category)
             .IsInEnum().WithMessage("Invalid category selected.");
        RuleFor(p => p.UnitPrice)
            .GreaterThan(0).WithMessage("Product price must be greater than zero.");
        RuleFor(p => p.QuantityInStock)
            .GreaterThanOrEqualTo(0).WithMessage("Product stock cannot be negative.");
    }
}
