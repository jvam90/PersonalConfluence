using FluentValidation;
using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.UpdateKnowledgeList
{
    public class UpdateKnowledgeListCommandHandler
    {
        private readonly IKnowledgeListRepository repository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IValidator<UpdateKnowledgeListCommand> validator;

        public UpdateKnowledgeListCommandHandler(IKnowledgeListRepository repository, IUnitOfWork unitOfWork, IValidator<UpdateKnowledgeListCommand> validator)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
            this.validator = validator;
        }
        public async Task Handle(UpdateKnowledgeListCommand command)
        {
            var validationResult = validator.Validate(command);

            if (!validationResult.IsValid)
            {
                throw new CustomValidationException(validationResult);
            }

            var listaConhecimento = await repository.GetById(command.Id);

            if (listaConhecimento.Name != command.Name)
            {
            }

            if (listaConhecimento.Description != command.Description)
            {
            }

            try
            {
                await repository.Update(listaConhecimento);
                await unitOfWork.Commit();
            }catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }

        }
    }
}
