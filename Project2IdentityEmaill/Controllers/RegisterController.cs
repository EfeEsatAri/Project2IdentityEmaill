using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project2IdentityEmaill.Dtos;
using Project2IdentityEmaill.Entities;
using Project2IdentityEmaill.Services;

namespace Project2IdentityEmaill.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserRegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // FOTO YÜKLEME
            string imagePath = "/images/default.png";

            if (model.ImageFile != null)
            {
                var extension = Path.GetExtension(model.ImageFile.FileName);
                var newImageName = Guid.NewGuid() + extension;
                var location = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot/images/", newImageName);

                using var stream = new FileStream(location, FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);

                imagePath = "/images/" + newImageName;
            }

            // CONFIRM CODE
            Random rnd = new Random();
            int x = rnd.Next(100000, 999999);

            AppUser appUser = new AppUser()
            {
                Name = model.Name,
                SurName = model.Surname,
                Email = model.Email,
                UserName = model.Username,
                ImageUrl = imagePath,
                ConfirmCode = x.ToString(),
                IsEmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(appUser, model.Password);

            if (result.Succeeded)
            {
                TempData["Mail"] = appUser.Email;

                MailService mailService = new MailService();
                mailService.SendMail(appUser.Email, appUser.ConfirmCode);

                return RedirectToAction("ConfirmCode","ConfirmMail");
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }

            return View(model);
        }
    }
}
