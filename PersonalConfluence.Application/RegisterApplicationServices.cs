using Microsoft.Extensions.DependencyInjection;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Commands.CreateKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Commands.DeleteKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryAllKnowledgeLists;
using PersonalConfluence.Application.Features.Page.Commands.CreatePage;
using PersonalConfluence.Application.Features.Page.Commands.UpdatePage;
using PersonalConfluence.Application.Features.Page.Commands.DeletePage;
using PersonalConfluence.Application.Features.Page.Queries.GetPageById;
using PersonalConfluence.Application.Features.Attachment.Commands.CreateAttachment;
using PersonalConfluence.Application.Features.Attachment.Commands.UpdateAttachment;
using PersonalConfluence.Application.Features.Attachment.Commands.DeleteAttachment;
using PersonalConfluence.Application.Features.Attachment.Queries.GetAttachmentById;
using PersonalConfluence.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos;
using PersonalConfluence.Application.Features.Attachment.Dtos;

namespace PersonalConfluence.Application
{
    public static class RegisterApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IMediator, MediatorImpl>();

            // Knowledge List Handlers
            services.AddScoped<IRequestHandler<CreateKnowledgeListCommand, Guid>, CreateKnowledgeListCommandHandler>();
            services.AddScoped<IRequestHandler<KnowledgeListQuery, KnowledgeListDto>, KnowledgeListQueryHandler>();
            services.AddScoped<IRequestHandler<DeleteKnowledgeListCommand, bool>, DeleteKnowledgeListCommandHandler>();
            services.AddScoped<IRequestHandler<QueryAllKnowledgeListsQuery, List<KnowledgeListDto>>, QueryAllKnowledgeListsQueryHandler>();

            // Page Handlers
            services.AddScoped<IRequestHandler<CreatePageCommand, Guid>, CreatePageCommandHandler>();
            services.AddScoped<IRequestHandler<UpdatePageCommand, bool>, UpdatePageCommandHandler>();
            services.AddScoped<IRequestHandler<DeletePageCommand, bool>, DeletePageCommandHandler>();
            services.AddScoped<IRequestHandler<GetPageByIdQuery, PageDto>, GetPageByIdQueryHandler>();

            // Attachment Handlers
            services.AddScoped<IRequestHandler<CreateAttachmentCommand, Guid>, CreateAttachmentCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateAttachmentCommand, bool>, UpdateAttachmentCommandHandler>();
            services.AddScoped<IRequestHandler<DeleteAttachmentCommand, bool>, DeleteAttachmentCommandHandler>();
            services.AddScoped<IRequestHandler<GetAttachmentByIdQuery, AttachmentDto>, GetAttachmentByIdQueryHandler>();

            return services;
        }
    }
}
