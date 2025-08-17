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
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AAePizzaHubContext aAePizzaHubContext) : base(aAePizzaHubContext)
        {

        }

        public async Task<User> GetUserByUsernameAsync(string userName)
        {
            return await _dbContext
                .Users
                .Include(x=>x.Roles)
                .FirstOrDefaultAsync(x=>x.Email == userName);
        }
    }
}
