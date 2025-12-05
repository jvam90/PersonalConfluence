using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos
{
    public class PageVersionDto
    {
        public Guid Id { get; set; }

        public int VersionNumber { get; set; }

        public string PageContent { get; set; } = null!;
    }
}
