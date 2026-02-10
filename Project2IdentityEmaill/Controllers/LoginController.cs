using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project2IdentityEmaill.Dtos;
using Project2IdentityEmaill.Entities;

namespace Project2IdentityEmaill.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;

        public LoginController(SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult UserLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UserLogin(LoginUserDto loginUserDto)
        {
            // SÖZLEŞME KONTROLÜ
            if (!loginUserDto.IsAgreementAccepted)
            {
                ModelState.AddModelError("", "Kullanım sözleşmesini kabul etmelisiniz.");
                return View(loginUserDto);
            }

            if (!ModelState.IsValid)
            {
                return View(loginUserDto);
            }

            var result = await _signInManager.PasswordSignInAsync(
                loginUserDto.Username,
                loginUserDto.Password,
                false,
                false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(loginUserDto);
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync(); 
            return RedirectToAction("UserLogin", "Login"); 
        }
    }
}
