using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Commands.UpdatePage
{
    public class UpdatePageCommandHandler : IRequestHandler<UpdatePageCommand, bool>
    {
        private readonly IWriteRepository<Domain.Entities.Page> repository;
        private readonly IReadRepository<Domain.Entities.Page> readRepository;
        private readonly IUnitOfWork unitOfWork;

        public UpdatePageCommandHandler(
            IWriteRepository<Domain.Entities.Page> repository,
            IReadRepository<Domain.Entities.Page> readRepository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.readRepository = readRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdatePageCommand command)
        {
            try
            {
                var page = await readRepository.GetById(command.Id);

                if (page == null)
                {
                    throw new NotFoundException($"Page with ID {command.Id} not found.");
                }

                page.UpdateContent(command.Content);
                await repository.Update(page);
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
