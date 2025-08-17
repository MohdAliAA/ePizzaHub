
using AAePizzaHub.Models.ApiModels.Requests;

namespace AAePizzaHub.Core.Contracts
{
    public interface IUserService
    {
        Task<bool> CreateUserRequestAsync(CreateUserRequest createUserRequest);
        Task<bool> CreateRegisterRequestAsync(RegisterUserRequest registerUserRequest);
    }
}
