using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAePizzaHub.Core.Response
{
    public class ValidateUserResponse
    {
        public string UserName { get; set; }
        public string Email { get; set; }

        public int UserId { get; set; }
        public List<string> Roles { get; set; }
    }
}
