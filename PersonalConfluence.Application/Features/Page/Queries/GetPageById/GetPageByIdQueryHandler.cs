using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Application.Exceptions;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Application.Features.Page.Queries.GetPageById
{
    public class GetPageByIdQueryHandler : IRequestHandler<GetPageByIdQuery, PageDto>
    {
        private readonly IReadRepository<Domain.Entities.Page> repository;

        public GetPageByIdQueryHandler(IReadRepository<Domain.Entities.Page> repository)
        {
            this.repository = repository;
        }

        public async Task<PageDto> Handle(GetPageByIdQuery request)
        {
            var page = await repository.GetById(request.Id);

            if (page == null)
            {
                throw new NotFoundException($"Page with ID {request.Id} not found.");
            }

            var pageDto = new PageDto
            {
                Id = page.Id,
                Title = page.Title,
                Content = page.Content,
                CreatedAt = page.CreatedAt,
                UpdatedAt = page.UpdatedAt,
                PageVersionId = page.PageVersionId,
                PageVersionDto = new PageVersionDto
                {
                    Id = page.PageVersion.Id,
                    VersionNumber = page.PageVersion.VersionNumber,
                    PageContent = page.PageVersion.PageContent
                },
                KnowledgeListId = page.KnowledgeListId,
                KnowledgeListDto = new KnowledgeListDto
                {
                    Id = page.KnowledgeList.Id,
                    Nome = page.KnowledgeList.Name,
                    Descricao = page.KnowledgeList.Description
                }
            };

            return pageDto;
        }
    }
}
