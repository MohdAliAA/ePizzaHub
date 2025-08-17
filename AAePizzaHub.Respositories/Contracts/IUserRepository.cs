using AAePizzaHub.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Contracts
{
    public interface IUserRepository : IGenericRepository<User>
    {
        /// <summary>
        /// Get user by username
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<User> GetUserByUsernameAsync(string userName);
        
    }
}
