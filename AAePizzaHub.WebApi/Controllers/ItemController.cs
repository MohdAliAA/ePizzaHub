using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Models.ApiModels;
using AAePizzaHub.Models.ApiModels.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AAePizzaHub.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        [Route("getItems")]
        public async Task<IEnumerable<ItemResponse>> GetItems()
        {
            var items = await _itemService.GetAllItems();
            return items;
         }
    } }
