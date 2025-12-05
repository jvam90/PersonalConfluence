using FluentValidation;
using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.DeleteKnowledgeList
{
    public class DeleteKnowledgeListCommandHandler : IRequestHandler<DeleteKnowledgeListCommand, bool>
    {
        private readonly IKnowledgeListRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteKnowledgeListCommandHandler(IKnowledgeListRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteKnowledgeListCommand command)
        {
            try
            {
                var knowledgeList = await repository.GetById(command.Id);

                if (knowledgeList == null)
                {
                    throw new NotFoundException($"Knowledge List with ID {command.Id} not found.");
                }

                await repository.Delete(knowledgeList);
                await unitOfWork.Commit();

                return true;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
