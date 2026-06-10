using System.Linq;
using System.Threading.Tasks;
using Gamesapp2.Data;
using Gamesapp2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gamesapp2.Controllers
{
    public class FriendController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FriendController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Friends()
        {
            var userId = _userManager.GetUserId(User);

            var vm = new FriendsViewModel
            {
                Friends = _context.Friends
                        .Where(f => f.UserId == userId)
                        .Include(f => f.Friend)
                        .ToList()
            };

            return View(vm);
        }

        // SEARCH
        [HttpPost]
        public IActionResult Search(string searchQuery)
        {
            var vm = new FriendsViewModel();
            vm.SearchQuery = searchQuery;

            var user = _context.Users
                               .FirstOrDefault(u => u.UserName == searchQuery);

            if (user == null)
            {
                vm.ErrorMessage = "No user found with that username.";
            }
            else
            {
                vm.SearchedUser = user;
            }

            // Load current friends
            var userId = _userManager.GetUserId(User);
            vm.Friends = _context.Friends
                .Where(f => f.UserId == userId)
                .Include(f => f.Friend)
                .ToList();

            return View("Friends", vm);
        }

        // ADD FRIEND
        [HttpPost]
        public IActionResult Add(string friendId)
        {
            if (friendId == null)
            {
                return RedirectToAction("Friends");
            }

            var userId = _userManager.GetUserId(User);

            if (!_context.Friends.Any(f => f.UserId == userId && f.FriendId == friendId))
            {
                _context.Friends.Add(new FriendModel
                {
                    UserId = userId,
                    FriendId = friendId
                });

                _context.SaveChanges();
            }

            return RedirectToAction("Friends");
        }

        // REMOVE FRIEND
        [HttpPost]
        public IActionResult Remove(int id)
        {
            var friendship = _context.Friends.Find(id);

            if (friendship != null)
            {
                _context.Friends.Remove(friendship);
                _context.SaveChanges();
            }

            return RedirectToAction("Friends");
        }
    }

}
