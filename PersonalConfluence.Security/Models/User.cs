using Microsoft.AspNetCore.Identity;
using PersonalConfluence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Security.Models
{
    public class User: IdentityUser
    {
        public ICollection<KnowledgeList> KnowledgeLists { get; set; }
    }
}
