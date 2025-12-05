using PersonalConfluence.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Domain.Entities
{
    public class KnowledgeList
    {

        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public ICollection<Page> Pages { get; private set; }

        public KnowledgeList()
        {
            
        }

        public KnowledgeList(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"{nameof(Name)} cannot be empty.");
            }

            if (string.IsNullOrEmpty(description))
            {
                throw new BusinessRuleException($"{nameof(Description)} cannot be empty.");
            }

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            Pages = new List<Page>();
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"{nameof(Name)} cannot be empty.");
            }

            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new BusinessRuleException($"{nameof(Description)} cannot be empty.");
            }

            Description = description;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
