using FitCheck.Web.Models.Domain;
using FitCheck.Web.Models.ViewModels;
using FitCheck.Web.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCheck.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordHasher<User> passwordHasher;

        public AccountController(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel loginViewModel)
        {
            if (string.IsNullOrWhiteSpace(loginViewModel.Email) ||
                string.IsNullOrWhiteSpace(loginViewModel.Password))
            {
                ViewBag.ErrorMessage =
                    "Please enter your email and password.";

                return View(loginViewModel);
            }

            var user = userRepository.GetByEmail(
                loginViewModel.Email.Trim());

            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid email or password.";

                return View(loginViewModel);
            }

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginViewModel.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.ErrorMessage = "Invalid email or password.";

                return View(loginViewModel);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    user.Username),

                new Claim(ClaimTypes.Email,
                    user.Email)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(
                claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }
    }
}