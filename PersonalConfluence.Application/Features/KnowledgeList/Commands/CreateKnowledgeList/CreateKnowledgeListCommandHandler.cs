using FluentValidation;
using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using PersonalConfluence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.CreateKnowledgeList
{
    public class CreateKnowledgeListCommandHandler : IRequestHandler<CreateKnowledgeListCommand, Guid>
    {
        private readonly IKnowledgeListRepository repository;

        private readonly IUnitOfWork unitOfWork;

        public CreateKnowledgeListCommandHandler(IKnowledgeListRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;

            this.unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(CreateKnowledgeListCommand command)
        {
            var listaDeConhecimento = new Domain.Entities.KnowledgeList(command.Name, command.Description);

            try
            {
                var result = await repository.Add(listaDeConhecimento);

                await unitOfWork.Commit();

                return result.Id;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();

                throw;
            }
            
        }
    }
}
