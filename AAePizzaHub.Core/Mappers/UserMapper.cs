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
    public class UserMapper :Profile
    {
        public UserMapper()
        {
            CreateMap<CreateUserRequest, User>();
            CreateMap<RegisterUserRequest, User>();
        }
    }
}
