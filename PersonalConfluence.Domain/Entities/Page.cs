using PersonalConfluence.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Domain.Entities
{
    public class Page
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = null!;
        public string Content { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public Guid PageVersionId { get; set; }
        public PageVersion PageVersion { get; private set; }
        public Guid KnowledgeListId { get; private set; }
        public KnowledgeList KnowledgeList { get; private set; }

        public Guid? AttachmentId { get; set; }
        public Attachment? Attachment { get; set; }

        public Page()
        {

        }

        public Page(string title, string content, KnowledgeList knowledgeList)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new BusinessRuleException($"{nameof(Title)} cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new BusinessRuleException($"{nameof(Content)} cannot be empty.");
            }

            if (knowledgeList is null)
            {
                throw new BusinessRuleException($"{nameof(KnowledgeList)} cannot be empty.");
            }

            Id = Guid.NewGuid();
            Title = title;
            Content = content;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            PageVersion = new PageVersion();
            KnowledgeList = knowledgeList;
            KnowledgeListId = knowledgeList.Id;
            KnowledgeList.Pages.Add(this);

        }

        public void UpdateContent(string newContent)
        {
            if (string.IsNullOrWhiteSpace(newContent))
            {
                throw new BusinessRuleException($"{nameof(Content)} cannot be empty.");
            }

            Content = newContent;
            PageVersion.UpdateContent(newContent);
            UpdatedAt = DateTime.UtcNow;
        }

    }
}
