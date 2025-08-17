using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Respositories.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Concrete
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(AAePizzaHubContext aAePizzaHubContext) : base(aAePizzaHubContext)
        {
        }

        public async Task<int> getcartitemqtyAsync(Guid id)
        {
            int itemcount = await _dbContext.CartItems.Where(x=>x.CartId == id).CountAsync();
            return itemcount;
        }
    }
}
