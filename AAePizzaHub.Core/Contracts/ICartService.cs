using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Contracts
{
    public interface ICartService
    {
        Task<int> GetCartCOuntAsync(Guid cardId);
    }
}
