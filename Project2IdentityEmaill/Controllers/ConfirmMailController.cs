using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project2IdentityEmaill.Dtos;
using Project2IdentityEmaill.Entities;
using System.Text.RegularExpressions;

namespace Project2IdentityEmaill.Controllers
{
    [AllowAnonymous]
    public class ConfirmMailController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public ConfirmMailController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult ConfirmCode()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmCode(ConfirmCodeDto dto)
        {
            var email = TempData["Mail"]?.ToString();
            TempData.Keep("Mail"); // TempData düşmesin

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("CreateUser", "Register");
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı.");
                return View(dto);
            }

            // 6 haneli rakam kontrolü
            if (!Regex.IsMatch(dto.Code ?? "", @"^\d{6}$"))
            {
                ModelState.AddModelError("", "Kod 6 haneli rakam olmalıdır.");
                return View(dto);
            }

            // Kod doğru mu?
            if (user.ConfirmCode == dto.Code)
            {
                user.IsEmailConfirmed = true;
                user.EmailConfirmed = true;
                user.TwoFactorEnabled = true;
                user.ConfirmCode = null;

                var updateResult = await _userManager.UpdateAsync(user);

                if (updateResult.Succeeded)
                {
                    TempData.Remove("Mail"); 
                    return RedirectToAction("UserLogin", "Login");
                }
                else
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(dto);
                }
            }

            ModelState.AddModelError("", "Doğrulama kodu hatalı.");
            return View(dto);
        }
    }
}
