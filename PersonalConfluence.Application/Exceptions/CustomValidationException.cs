using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Exceptions
{
    public class CustomValidationException : Exception
    {
        public List<string> ErrosValidacao { get; set; } = [];

        public CustomValidationException(ValidationResult validationResult)
        {
            foreach (var validation in validationResult.Errors)
            {
                ErrosValidacao.Add(validation.ErrorMessage);
            }
        }
    }
}
