using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Commands.UpdatePage
{
    public class UpdatePageCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
    }
}
