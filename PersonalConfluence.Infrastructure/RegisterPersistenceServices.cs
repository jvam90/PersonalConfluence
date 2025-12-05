using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalConfluence.Application.Contracts.Persistence;
using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Domain.Entities;
using PersonalConfluence.Persistence.Repositories;
using PersonalConfluence.Persistence.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence
{
    public static class RegisterPersistenceServices
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection servicos)
        {
            servicos.AddDbContext<AppDbContext>(opcoes =>
            {
                opcoes.UseNpgsql("name=database");
            });

            // Knowledge List Repository
            servicos.AddScoped<IKnowledgeListRepository, KnowledgeListRepository>();
            servicos.AddScoped<IReadRepository<KnowledgeList>>(provider => provider.GetRequiredService<IKnowledgeListRepository>());
            servicos.AddScoped<IWriteRepository<KnowledgeList>>(provider => provider.GetRequiredService<IKnowledgeListRepository>());

            // Page Repository
            servicos.AddScoped<IPageRepository, PageRepository>();
            servicos.AddScoped<IReadRepository<Page>>(provider => provider.GetRequiredService<IPageRepository>());
            servicos.AddScoped<IWriteRepository<Page>>(provider => provider.GetRequiredService<IPageRepository>());

            // Attachment Repository
            servicos.AddScoped<IAttachmentRepository, AttachmentRepository>();
            servicos.AddScoped<IReadRepository<Attachment>>(provider => provider.GetRequiredService<IAttachmentRepository>());
            servicos.AddScoped<IWriteRepository<Attachment>>(provider => provider.GetRequiredService<IAttachmentRepository>());

            servicos.AddScoped<IUnitOfWork, UnitOfWorkEFCore>();

            return servicos;
        }
    }
}
