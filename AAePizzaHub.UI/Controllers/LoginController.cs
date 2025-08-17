using AAePizzaHub.UI.Models;
using AAePizzaHub.UI.Models.ApiResponseModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace AAePizzaHub.UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModels loginViewModels)
         {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("ePizaApi");
                var userDetails = client.GetFromJsonAsync<ValidateUserResponse>(
                                    $"Auth?userName={loginViewModels.EmailAddress}&password={loginViewModels.Password}");

                if (userDetails != null)
                {
                    ///remove hoga
                    List<Claim> claims = [new Claim(ClaimTypes.Name, "xyz.com")];
                    await GenerateTicket(claims);
                }
            }
            return RedirectToAction("Index", "Dashboard");
        }

        public async Task<IActionResult> Logout()
        {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                //return RedirectToAction("Index", "Dashboard");

            return RedirectToAction("Login", "Login");
        }

        private async Task GenerateTicket(List<Claim> claims)
        {
            var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties()
            {
                IsPersistent = false,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
            });
        }

        [HttpGet]
        public async Task<IActionResult> RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterUser(RegisterUserViewModel registerUserViewModel)
        {
            if (ModelState.IsValid)
            {
                var registerUser = new RegisterUserRequest
                {
                    Name = registerUserViewModel.Name,
                    Email = registerUserViewModel.Email,
                    Password = registerUserViewModel.Password,
                    ConfirmPassword = registerUserViewModel.ConfirmPassword,
                    PhoneNumber = registerUserViewModel.PhoneNumber
                };
                var client = _httpClientFactory.CreateClient("ePizaApi");
                var userDetails = await client.PostAsJsonAsync("Users/register", registerUser);
                userDetails.EnsureSuccessStatusCode();
            }
            return RedirectToAction("Login", "Login");

        }



    }
}
