using PersonalConfluence.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Domain.Entities
{
    public class PageVersion
    {
        private const int InitialVersion = 1;

        public Guid Id { get; set; }

        public int VersionNumber { get; private set; }

        public string PageContent { get; private set; } = null!;

        public PageVersion()
        {
            VersionNumber = InitialVersion;
            PageContent = string.Empty;
        }

        public void UpdateContent(string newContent)
        {
            if (string.IsNullOrWhiteSpace(newContent))
            {
                throw new BusinessRuleException($"{nameof(PageContent)} cannot be empty.");
            }

            PageContent = newContent;
            VersionNumber += 1;
        }
    }
}
