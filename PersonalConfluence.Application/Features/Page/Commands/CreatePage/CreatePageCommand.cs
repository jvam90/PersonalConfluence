using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Commands.CreatePage
{
    public class CreatePageCommand : IRequest<Guid>
    {
        public required string Title { get; set; }
        public required string Content { get; set; }
        public required Guid KnowledgeListId { get; set; }
    }
}
