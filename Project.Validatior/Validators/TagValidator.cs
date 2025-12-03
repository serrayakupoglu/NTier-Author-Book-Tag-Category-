using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Project.Bll.Dtos;
using Project.Validatior.Models.RequestModels.Tags;

namespace Project.Validatior.Validators
{
    public class TagValidator : AbstractValidator<CreateTagRequestModel>
    {
        public TagValidator() {
            RuleFor(x => x.TagName).NotEmpty().MaximumLength(100);


        }

    }
}
