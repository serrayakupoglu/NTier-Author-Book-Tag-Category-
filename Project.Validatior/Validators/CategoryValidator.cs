using FluentValidation;
using Project.Validator.Models.RequestModels.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validatior.Validators
{
    public class CategoryValidator : AbstractValidator<CreateCategoryRequestModel>
    {
        public CategoryValidator() {
            RuleFor(x => x.CategoryName)
            .NotEmpty().WithMessage("Kategori adı zorunludur.")
            .MaximumLength(100);

        }
    }
}
