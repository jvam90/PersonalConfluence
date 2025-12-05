using PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Queries.GetPageById
{
    public class GetPageByIdQuery : IRequest<PageDto>
    {
        public required Guid Id { get; set; }
    }
}
