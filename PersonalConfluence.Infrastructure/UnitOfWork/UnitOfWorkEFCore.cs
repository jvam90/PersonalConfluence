using PersonalConfluence.Application.Contracts.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence.UnitOfWork
{
    public class UnitOfWorkEFCore : IUnitOfWork
    {
        private readonly AppDbContext appDbContext;

        public UnitOfWorkEFCore(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        async Task IUnitOfWork.Commit()
        {
            await appDbContext.SaveChangesAsync();
        }

        Task IUnitOfWork.Rollback()
        {
            return Task.CompletedTask;
        }
    }
}
