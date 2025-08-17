using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Respositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Concrete
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(AAePizzaHubContext aAePizzaHubContext) : base(aAePizzaHubContext)
        {
        }
    }
}
