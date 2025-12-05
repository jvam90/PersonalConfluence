using FluentValidation;
using FluentValidation.Results;
using PersonalConfluence.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Utils
{
    public class MediatorImpl : IMediator
    {
        private readonly IServiceProvider serviceProvider;

        public MediatorImpl(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());

            var validator = serviceProvider.GetService(validatorType);

            if (validator is not null)
            {
                var validationMethod = validatorType.GetMethod("ValidateAsync");

                var validationTask = (Task)validationMethod!.Invoke(validator, new object[] { request, CancellationToken.None })!;

                await validationTask;

                var result = validationTask.GetType().GetProperty("Result");

                var validationResult = (ValidationResult)result!.GetValue(validationTask)!;

                if (!validationResult.IsValid)
                {
                    throw new CustomValidationException(validationResult);
                }
            }

            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

            var handler = serviceProvider.GetService(handlerType);

            if (handler == null)
            {
                throw new MediatorException($"Handler not found for {request.GetType().Name}");
            }

            var handleMethod = handlerType.GetMethod("Handle");

            return await (Task<TResponse>)handleMethod.Invoke(handler, new object[] { request })!;
        }
    }
}
