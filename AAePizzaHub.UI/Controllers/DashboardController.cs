using AAePizzaHub.Models.ApiModels.Requests;
using AAePizzaHub.UI.Models.ApiResponseModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AAePizzaHub.UI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {

            var client = _httpClientFactory.CreateClient("ePizaApi");
            var itemsview = await client.GetFromJsonAsync<ApiResponsesFormatModel<IEnumerable<ItemResponseModel>>>("Item/getItems");

            if(itemsview!.Success)
            {
                return View(itemsview.Data);

            }
            return View();
        }
    }
}
