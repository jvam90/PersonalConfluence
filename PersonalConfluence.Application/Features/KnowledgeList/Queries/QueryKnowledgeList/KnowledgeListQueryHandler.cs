using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList
{
    public class KnowledgeListQueryHandler : IRequestHandler<KnowledgeListQuery, KnowledgeListDto>
    {
        private readonly IReadRepository<Domain.Entities.KnowledgeList> repository;

        public KnowledgeListQueryHandler(IReadRepository<Domain.Entities.KnowledgeList> repository)
        {
            this.repository = repository;
        }

        public async Task<KnowledgeListDto> Handle(KnowledgeListQuery request)
        {
            var knowledgeList = await repository.GetById(request.Id);

            if (knowledgeList == null)
            {
                throw new NotFoundException();
            }

            var dto = knowledgeList.ToDTO();

            return dto;

        }
    }
}
