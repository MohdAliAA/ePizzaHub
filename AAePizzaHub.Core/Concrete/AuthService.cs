using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Core.Response;
using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Models.ApiModels.Requests;
using AAePizzaHub.Respositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ValidateUserResponse> ValidateUserAsync(string username, string password)
        {
            var userdetails = await _userRepository.GetUserByUsernameAsync(username);
            if(userdetails == null)
            
            throw new Exception($"User does not exist with {username} from given Email Address");

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, userdetails.Password);

            if (isValidPassword)
            {
                return new ValidateUserResponse
                {
                    Email = userdetails.Email,
                    UserName = userdetails.Name,
                    UserId = userdetails.Id,
                    Roles = userdetails.Roles.Select(x=>x.Name).ToList()
                };
            }
            else
            {
                throw new Exception($"Invalid Password for {username}");
            }   
        }

    }
}
