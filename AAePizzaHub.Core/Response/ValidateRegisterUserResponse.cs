using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Response
{
    public class ValidateRegisterUserResponse
    {
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public int UserId { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
