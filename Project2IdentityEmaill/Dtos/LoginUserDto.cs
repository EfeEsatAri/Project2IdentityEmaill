using System.ComponentModel.DataAnnotations;

namespace Project2IdentityEmaill.Dtos
{
    public class LoginUserDto
    {
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre boş bırakılamaz")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Sözleşmeyi kabul etmelisiniz")]
        public bool IsAgreementAccepted { get; set; }
    }
}