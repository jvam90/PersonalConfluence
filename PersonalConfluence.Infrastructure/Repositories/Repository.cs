using Microsoft.EntityFrameworkCore;
using PersonalConfluence.Application.Contracts.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        
        private readonly AppDbContext appDbContext;

        public Repository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public Task Delete(T entity)
        {
            appDbContext.Remove(entity);

            return Task.CompletedTask;

        }

        public Task Update(T entity)
        {
            appDbContext.Update(entity);

            return Task.CompletedTask;
        }

        public async Task<T> GetById(Guid id)
        {
            return await appDbContext.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await appDbContext.Set<T>().ToListAsync();
        }

        public Task<T> Add(T entity)
        {
            appDbContext.Add(entity);

            return Task.FromResult(entity);
        }
    }
}
