using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Features.Attachment.Dtos;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Queries.GetAttachmentById
{
    public class GetAttachmentByIdQueryHandler : IRequestHandler<GetAttachmentByIdQuery, AttachmentDto>
    {
        private readonly IReadRepository<Domain.Entities.Attachment> repository;

        public GetAttachmentByIdQueryHandler(IReadRepository<Domain.Entities.Attachment> repository)
        {
            this.repository = repository;
        }

        public async Task<AttachmentDto> Handle(GetAttachmentByIdQuery request)
        {
            var attachment = await repository.GetById(request.Id);

            if (attachment == null)
            {
                throw new NotFoundException($"Attachment with ID {request.Id} not found.");
            }

            var attachmentDto = new AttachmentDto
            {
                Id = attachment.Id,
                Name = attachment.Name,
                URL = attachment.URL,
                PageId = attachment.PageId
            };

            return attachmentDto;
        }
    }
}
