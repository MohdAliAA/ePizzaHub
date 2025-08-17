using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Models.ApiModels.Requests;
using AAePizzaHub.Respositories.Contracts;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Concrete
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;

        public ItemService(IItemRepository itemRepository, IMapper mapper)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ItemResponse>> GetAllItems()
        {
            var items = _itemRepository.GetAll();
            var itemResponses = _mapper.Map<IEnumerable<ItemResponse>>(items);
            return itemResponses;

        }
    }
}
