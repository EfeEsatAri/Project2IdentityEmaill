using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2IdentityEmaill.Context;
using Project2IdentityEmaill.Entities;
using Project2IdentityEmaill.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Project2IdentityEmaill.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var email = user?.Email;

            var starredMessages = _context.Messages
    .Include(m => m.MessageCategory)
    .Where(m => m.ReceiverEmail == email && m.IsStarred == true)
    .OrderByDescending(m => m.SendDate)
    .ToList();


            var model = new DashboardViewModel
            {
                StarredMessages = _context.Messages.Count(x => x.ReceiverEmail == email && x.IsStarred),
                UnreadMessages = _context.Messages.Count(x => x.ReceiverEmail == email && !x.IsStatus),
                TotalCategories = _context.MessageCategories.Count(),

                TotalMessages = _context.Messages.Count(),
                IncomingMessages = _context.Messages.Count(m => m.ReceiverEmail == email),
                SentMessages = _context.Messages.Count(m => m.SenderEmail == email),
                TotalUsers = _userManager.Users.Count(),
                Last5Messages = starredMessages
            };

            return View(model);
        }
    }
}
