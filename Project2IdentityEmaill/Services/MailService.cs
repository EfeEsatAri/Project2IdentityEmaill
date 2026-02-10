using MailKit.Net.Smtp;
using MimeKit;
using MailKit.Security;

namespace Project2IdentityEmaill.Services
{
    public class MailService
    {
        public void SendMail(string toEmail, string code)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("efeesat00@gmail.com"));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "Doğrulama Kodunuz";

            email.Body = new TextPart("plain")
            {
                Text = "Doğrulama Kodunuz: " + code
            };

            using var smtp = new SmtpClient();
            smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            smtp.Authenticate("efeesat00@gmail.com", "tfaw iojy twsu yral");
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}
