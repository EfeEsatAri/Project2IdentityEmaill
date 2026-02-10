using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Project2IdentityEmaill.Dtos;

namespace Project2IdentityEmaill.Controllers
{
    [AllowAnonymous]
    public class EmailController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(MailRequestDto mailRequestDto)
        {
            MimeMessage mimeMessage = new MimeMessage();

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Admin Identity", "efeesat00@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo=new MailboxAddress("User", mailRequestDto.ReceiverEmail);
            mimeMessage.To.Add(mailboxAddressTo);

            mimeMessage.Subject = mailRequestDto.Subject;

            var bodyBuilder=new BodyBuilder();
            bodyBuilder.TextBody=mailRequestDto.MessageDetail;
            mimeMessage.Body=bodyBuilder.ToMessageBody();

            SmtpClient client=new SmtpClient();
            client.Connect("smtp.gmail.com", 587, false);
            client.Authenticate("efeesat00@gmail.com", "tfaw iojy twsu yral");
            client.Send(mimeMessage);
            client.Disconnect(true);

            return RedirectToAction("Sendbox");
        }
    }
}
