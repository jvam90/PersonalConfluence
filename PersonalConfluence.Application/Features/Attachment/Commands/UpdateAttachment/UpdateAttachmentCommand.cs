using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Commands.UpdateAttachment
{
    public class UpdateAttachmentCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string URL { get; set; }
    }
}
