using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Attachment.Commands.DeleteAttachment
{
    public class DeleteAttachmentCommandHandler : IRequestHandler<DeleteAttachmentCommand, bool>
    {
        private readonly IWriteRepository<Domain.Entities.Attachment> repository;
        private readonly IReadRepository<Domain.Entities.Attachment> readRepository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteAttachmentCommandHandler(
            IWriteRepository<Domain.Entities.Attachment> repository,
            IReadRepository<Domain.Entities.Attachment> readRepository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.readRepository = readRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteAttachmentCommand command)
        {
            try
            {
                var attachment = await readRepository.GetById(command.Id);

                if (attachment == null)
                {
                    throw new NotFoundException($"Attachment with ID {command.Id} not found.");
                }

                await repository.Delete(attachment);
                await unitOfWork.Commit();

                return true;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
