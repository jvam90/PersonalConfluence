using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos
{
    public class PageDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid PageVersionId { get; set; }
        public PageVersionDto PageVersionDto { get; set; }
        public Guid KnowledgeListId { get; set; }
        public KnowledgeListDto KnowledgeListDto { get; set; }
    }
}
