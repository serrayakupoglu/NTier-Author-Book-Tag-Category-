using FluentValidation;
using Project.Validatior.Models.RequestModels.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validatior.Validators
{
    public class BookValidator : AbstractValidator<CreateBookRequestModel>
    {
        public BookValidator() {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}
