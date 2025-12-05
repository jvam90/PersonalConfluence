using PersonalConfluence.Application.Features.Attachment.Dtos;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Queries.GetAttachmentById
{
    public class GetAttachmentByIdQuery : IRequest<AttachmentDto>
    {
        public required Guid Id { get; set; }
    }
}
