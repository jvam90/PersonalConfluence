using PersonalConfluence.Application.Contracts.Repositories;
using PersonalConfluence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence.Repositories
{
    public class KnowledgeListRepository : Repository<KnowledgeList>, IKnowledgeListRepository
    {
        public KnowledgeListRepository(AppDbContext appDbContext): base(appDbContext)
        {
            
        }
    }
}
