using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalConfluence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence.Configuration
{
    internal class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
    {
        public void Configure(EntityTypeBuilder<Attachment> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
            builder.Property(p => p.URL).HasMaxLength(2048).IsRequired();
            
            // One-to-one relationship: Page has one Attachment, Attachment belongs to one Page
            builder.HasOne(a => a.Page)
                .WithOne(p => p.Attachment)
                .HasForeignKey<Attachment>(a => a.PageId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
