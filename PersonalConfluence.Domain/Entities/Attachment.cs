using PersonalConfluence.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Domain.Entities
{
    public class Attachment
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string URL { get; set; }
        public Guid PageId { get; set; }
        public Page? Page { get; set; }

        public Attachment(string name, string url)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"{nameof(Name)} cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                throw new BusinessRuleException($"{nameof(URL)} cannot be empty.");
            }

            Name = name;
            URL = url;
        }
    }
}
