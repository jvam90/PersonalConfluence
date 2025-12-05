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

namespace PersonalConfluence.Application.Features.Page.Commands.CreatePage
{
    public class CreatePageCommandHandler : IRequestHandler<CreatePageCommand, Guid>
    {
        private readonly IWriteRepository<Domain.Entities.Page> pageRepository;
        private readonly IReadRepository<Domain.Entities.KnowledgeList> knowledgeListRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreatePageCommandHandler(
            IWriteRepository<Domain.Entities.Page> pageRepository,
            IReadRepository<Domain.Entities.KnowledgeList> knowledgeListRepository,
            IUnitOfWork unitOfWork)
        {
            this.pageRepository = pageRepository;
            this.knowledgeListRepository = knowledgeListRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreatePageCommand command)
        {
            try
            {
                var knowledgeList = await knowledgeListRepository.GetById(command.KnowledgeListId);

                if (knowledgeList == null)
                {
                    throw new NotFoundException($"Knowledge List with ID {command.KnowledgeListId} not found.");
                }

                var page = new Domain.Entities.Page(command.Title, command.Content, knowledgeList);
                var result = await pageRepository.Add(page);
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
