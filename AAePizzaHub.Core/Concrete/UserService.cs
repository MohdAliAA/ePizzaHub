using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Infrastructure.Models;
using AAePizzaHub.Models.ApiModels.Requests;
using AAePizzaHub.Respositories.Contracts;
using AutoMapper;


namespace AAePizzaHub.Core.Concrete
{
    public class UserService : IUserService
    {
        private readonly IRoleRepository _rolerepository;
        private readonly IUserRepository _userrepository;
        private readonly IMapper _mapper;

        public UserService(IRoleRepository rolerepository, IUserRepository userrepository, IMapper mapper)
        {
            _rolerepository = rolerepository;
            _userrepository = userrepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateUserRequestAsync(CreateUserRequest createUserRequest)
        {
            // 1. insert record in user table n user roles
            //2. hash password in db
            var role = _rolerepository.GetAll().Where( x => x.Name == "User").FirstOrDefault();
            if (role != null)
            {
                var user = _mapper.Map<User>(createUserRequest);
                user.Roles.Add(role);
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

               await _userrepository.Add(user);

               int insertedrows = await _userrepository.Commit();
                return insertedrows > 0;
            }
            return false;

        }

        public async Task<bool> CreateRegisterRequestAsync(RegisterUserRequest registerUserRequest)
        {
            var role = _rolerepository.GetAll().Where(x => x.Name== "User").FirstOrDefault();
            if(role != null)
            {
                var registerUser = _mapper.Map<User>(registerUserRequest);
                registerUser.Roles.Add(role);
                registerUser.Password = BCrypt.Net.BCrypt.HashPassword(registerUser.Password);
                await _userrepository.Add(registerUser);
                int insertedRows = await _userrepository.Commit();
                return insertedRows > 0;

            }
            return false;
        }


    }
}
