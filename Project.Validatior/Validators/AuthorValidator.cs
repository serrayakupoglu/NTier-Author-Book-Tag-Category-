using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Project.Bll.Dtos;
using Project.Validatior.Models.RequestModels.Authors;

namespace Project.Validatior.Validators
{
    public class AuthorValidator: AbstractValidator<CreateAuthorRequestModel>
    {
        public AuthorValidator()
        {
            RuleFor(x => x.AuthorName).NotEmpty().MaximumLength(100);
        }

    }
}
