using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.CreateKnowledgeList
{
    public class CreateKnowledgeListCommand: IRequest<Guid>
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
    }
}
