using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Respositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Concrete
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected AAePizzaHubContext _dbContext;

        public GenericRepository(AAePizzaHubContext aAePizzaHubContext)
        {
            _dbContext = aAePizzaHubContext;
        }

        public async Task<T> Add(T entity)
        {
           await _dbContext.Set<T>().AddAsync(entity);
            return entity;
        }

        public async Task<int> Commit()
        {
            return await _dbContext.SaveChangesAsync();
            
        }

        public IEnumerable<T> GetAll()
        {
            IQueryable<T> query = _dbContext.Set<T>();
            return query.ToList();
        }
    }
}
