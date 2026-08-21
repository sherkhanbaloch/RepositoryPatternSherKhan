using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternSherKhan.ViewModels;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RepositoryPatternSherKhan.Controllers
{
    public class AuthController : Controller
    {

        ILogger<AuthController> logger;

        public AuthController(ILogger<AuthController> logger)
        {
            this.logger = logger;
        }

        public IActionResult Login()
        {
            logger.LogInformation("Login page accessed.");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM login)
        {
            if (ModelState.IsValid)
            {
                if (login.UserName == "SuperAdmin" && login.Password == "123")
                {
                    var Claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, login.UserName),
                        new Claim(ClaimTypes.Role, "Admin")
                    };

                    var identity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    logger.LogInformation("User {UserName} logged in successfully.", login.UserName);

                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewData["ErrorMessage"] = "Invalid username or password.";
                    return View(new LoginVM());
                }
            }

            return View();
            throw new Exception("Something went wrong.");
        }

        public IActionResult AccessDenied()
        {
            logger.LogWarning("Access denied page accessed.");
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Auth");
        }

    }
}
