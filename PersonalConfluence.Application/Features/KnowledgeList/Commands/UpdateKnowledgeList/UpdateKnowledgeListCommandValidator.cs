using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.UpdateKnowledgeList
{
    public class UpdateKnowledgeListCommandValidator : AbstractValidator<UpdateKnowledgeListCommand>
    {
        public UpdateKnowledgeListCommandValidator()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("{PropertyName} is required.");
            RuleFor(p => p.Description).NotEmpty().WithMessage("{PropertyName} is required.");
        }
    }
}
