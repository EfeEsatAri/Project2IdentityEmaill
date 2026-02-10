using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using Project2IdentityEmaill.Context;
using Project2IdentityEmaill.Entities;

namespace Project2IdentityEmaill.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var values = _context.Messages
                .Include(x => x.MessageCategory) 
                .Where(x => x.ReceiverEmail == user.Email)
                .ToList();

            return View(values);
        }
        public async Task<IActionResult> Sendbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var values = _context.Messages
                .Include(x => x.MessageCategory)
                .Where(x => x.SenderEmail == user.Email)
                .OrderByDescending(x => x.SendDate)
                .ToList();

            return View(values);
        }

        [HttpGet]
        public IActionResult SendMessage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(Message message)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            message.SenderEmail = user.Email;
            message.SendDate = DateTime.Now;
            message.IsStatus = false;

            _context.Messages.Add(message);
            _context.SaveChanges();
            return RedirectToAction("Sendbox");
        }
        public IActionResult MessageDetail(int id)
        {
            var value = _context.Messages
                .Include(x => x.MessageCategory)
                .FirstOrDefault(x => x.MessageId == id);

            if (value == null)
                return NotFound();

            value.IsStatus = true;
            _context.SaveChanges();

            return View(value);
        }
        public IActionResult MessageDelete(int id)
        {
            var value = _context.Messages.Find(id);

            if (value == null)
                return NotFound();

            _context.Messages.Remove(value);
            _context.SaveChanges();

            return RedirectToAction("Inbox");
        }
        public IActionResult ToggleStar(int id)
        {
            var value = _context.Messages.Find(id);

            value.IsStarred = !value.IsStarred;

            _context.SaveChanges();

            return RedirectToAction("Inbox");
        }
        public IActionResult StarredMessages()
        {
            var starredMessages = _context.Messages
                .Include(m => m.MessageCategory)
                                          .Where(m => m.IsStarred)
                                          .ToList();

            return View(starredMessages);
        }

    }
}
