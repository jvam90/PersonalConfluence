using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Commands.DeletePage
{
    public class DeletePageCommandHandler : IRequestHandler<DeletePageCommand, bool>
    {
        private readonly IWriteRepository<Domain.Entities.Page> repository;
        private readonly IReadRepository<Domain.Entities.Page> readRepository;
        private readonly IUnitOfWork unitOfWork;

        public DeletePageCommandHandler(
            IWriteRepository<Domain.Entities.Page> repository,
            IReadRepository<Domain.Entities.Page> readRepository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.readRepository = readRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeletePageCommand command)
        {
            try
            {
                var page = await readRepository.GetById(command.Id);

                if (page == null)
                {
                    throw new NotFoundException($"Page with ID {command.Id} not found.");
                }

                await repository.Delete(page);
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
