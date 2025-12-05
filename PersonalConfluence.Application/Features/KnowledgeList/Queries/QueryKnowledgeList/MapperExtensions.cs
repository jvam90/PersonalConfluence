using PersonalConfluence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList
{
    internal static class MapperExtensions
    {
        public static KnowledgeListDto ToDTO(this PersonalConfluence.Domain.Entities.KnowledgeList knowledgeList)
        {
            var dto = new KnowledgeListDto
            {
                Id = knowledgeList.Id,
                Nome = knowledgeList.Name,
                Descricao = knowledgeList.Description
            };

            return dto;
        }
    }
}
