using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Models.ApiModels.Requests;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Mappers
{
    internal class ItemMapper : Profile
    {
        public ItemMapper()
        {
            // Define mappings here
            CreateMap<Item, ItemResponse>();
        }
    }
}
