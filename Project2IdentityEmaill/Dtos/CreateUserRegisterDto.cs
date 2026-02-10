using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Project2IdentityEmaill.Dtos
{
    public class CreateUserRegisterDto
    {
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı boş bırakılamaz")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz")]
        public string Username { get; set; }

        [Required(ErrorMessage = "E-posta boş bırakılamaz")]
        [EmailAddress(ErrorMessage = "Geçerli bir mail giriniz")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre boş bırakılamaz")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Şifre tekrar zorunlu")]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor")]
        public string ConfirmPassword { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
