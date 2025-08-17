using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Models.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace AAePizzaHub.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpGet]
        [Route("get-cart-count")]
        public async Task<IActionResult> GetCartCount(Guid guid)
        {
            var cartcount = _cartService.GetCartCOuntAsync(guid);

            ///THIS IS REPETITIVE CODE TO CALL SUCCESS RESPONSE USED MIDDLEWARE INSTEAD
            //ApiResponsesFormatModel<int> apiRequestFormat = new ApiResponsesFormatModel<int>(
            //    success: true,
            //    msg: "Cart count retrieved successfully",
            //    data: await cartcount
            //);

            return Ok(cartcount);
        }
    }
}
