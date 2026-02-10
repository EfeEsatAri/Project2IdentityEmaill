using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;


namespace Project2IdentityEmaill.Dtos
{
    public class UserEditDto
    {
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Soyad alanı boş bırakılamaz")]
        public string SurName { get; set; }

        [Required(ErrorMessage = "E-posta boş bırakılamaz")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz")]
        public string UserName { get; set; }

        public string? Password { get; set; }

        public IFormFile? Image { get; set; }

        public string? ImagePath { get; set; }
    }
}