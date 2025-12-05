using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Commands.DeleteAttachment
{
    public class DeleteAttachmentCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
    }
}
