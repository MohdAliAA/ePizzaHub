using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Respositories.Contracts
{
    public interface ICartRepository
    {
        Task<int> getcartitemqtyAsync(Guid id);
    }
}
