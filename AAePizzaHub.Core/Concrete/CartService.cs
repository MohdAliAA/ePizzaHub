using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Respositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Concrete
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }
        public async Task<int> GetCartCOuntAsync(Guid cardId)
        {
            var cartcount = await _cartRepository.getcartitemqtyAsync(cardId);
            if (cartcount > 0)
            {
                return cartcount;
            }
            else
            {
                return 0;
            }
        }
    }
}
