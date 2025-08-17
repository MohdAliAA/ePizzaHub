using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Respositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Concrete
{
    public class ItemRepository : GenericRepository<Item>, IItemRepository
    {
        public ItemRepository(AAePizzaHubContext aAePizzaHubContext) : base(aAePizzaHubContext)
        {

        }
    }
}
