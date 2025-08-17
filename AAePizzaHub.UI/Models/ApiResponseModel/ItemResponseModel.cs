using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.UI.Models.ApiResponseModel
{
    public class ItemResponseModel
    {
        public int Id { get; set; } = default!;

        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public decimal UnitPrice { get; set; } = default!;

        public string ImageUrl { get; set; } = default!;


    }
}
