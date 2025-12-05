using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryAllKnowledgeLists
{
    public class QueryAllKnowledgeListsQueryHandler : IRequestHandler<QueryAllKnowledgeListsQuery, List<KnowledgeListDto>>
    {
        private readonly IReadRepository<Domain.Entities.KnowledgeList> repository;

        public QueryAllKnowledgeListsQueryHandler(IReadRepository<Domain.Entities.KnowledgeList> repository)
        {
            this.repository = repository;
        }

        public async Task<List<KnowledgeListDto>> Handle(QueryAllKnowledgeListsQuery request)
        {
            var knowledgeLists = await repository.GetAll();

            var dtos = knowledgeLists.Select(kl => new KnowledgeListDto
            {
                Id = kl.Id,
                Nome = kl.Name,
                Descricao = kl.Description
            }).ToList();

            return dtos;
        }
    }
}
