using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList
{
    public class KnowledgeListQuery: IRequest<KnowledgeListDto>
    {
        public required Guid Id { get; set; }
    }
}
