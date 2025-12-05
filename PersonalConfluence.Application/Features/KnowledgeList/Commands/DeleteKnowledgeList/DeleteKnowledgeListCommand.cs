using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.KnowledgeList.Commands.DeleteKnowledgeList
{
    public class DeleteKnowledgeListCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
    }
}
