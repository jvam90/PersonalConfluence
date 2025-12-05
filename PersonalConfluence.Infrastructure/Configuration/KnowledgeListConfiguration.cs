using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalConfluence.Domain.Entities;
using PersonalConfluence.Security.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence.Configuration
{
    internal class KnowledgeListConfiguration : IEntityTypeConfiguration<KnowledgeList>
    {
        public void Configure(EntityTypeBuilder<KnowledgeList> builder)
        {
            builder.Property(prop => prop.Name).HasMaxLength(150).IsRequired();
            builder.Property(prop => prop.Description).HasMaxLength(150).IsRequired();
            builder.Property<string>("UserId").IsRequired();
            builder.HasOne<User>().WithMany().HasForeignKey("UserId");
        }
    }
}
