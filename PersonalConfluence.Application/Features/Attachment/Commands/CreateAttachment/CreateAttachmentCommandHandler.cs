using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using PersonalConfluence.Domain.Entities;
using PersonalConfluence.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Commands.CreateAttachment
{
    public class CreateAttachmentCommandHandler : IRequestHandler<CreateAttachmentCommand, Guid>
    {
        private readonly IWriteRepository<Domain.Entities.Attachment> attachmentRepository;
        private readonly IReadRepository<Domain.Entities.Page> pageRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreateAttachmentCommandHandler(
            IWriteRepository<Domain.Entities.Attachment> attachmentRepository,
            IReadRepository<Domain.Entities.Page> pageRepository,
            IUnitOfWork unitOfWork)
        {
            this.attachmentRepository = attachmentRepository;
            this.pageRepository = pageRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateAttachmentCommand command)
        {
            try
            {
                var page = await pageRepository.GetById(command.PageId);

                if (page == null)
                {
                    throw new NotFoundException($"Page with ID {command.PageId} not found.");
                }

                if (page.Attachment != null)
                {
                    throw new BusinessRuleException("Page already has an attachment. Remove the existing attachment first.");
                }

                var attachment = new Domain.Entities.Attachment(command.Name, command.URL)
                {
                    PageId = command.PageId
                };

                var result = await attachmentRepository.Add(attachment);
                await unitOfWork.Commit();

                return result.Id;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
