using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Commands.CreateAttachment
{
    public class CreateAttachmentCommand : IRequest<Guid>
    {
        public required string Name { get; set; }
        public required string URL { get; set; }
        public required Guid PageId { get; set; }
    }
}
