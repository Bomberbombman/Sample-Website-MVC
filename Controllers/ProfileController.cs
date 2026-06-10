using Gamesapp2.Data;
using Gamesapp2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ProfileController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Profile()
    {
        // Get the currently logged-in user
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge(); // redirect to login if not authenticated

        // Get posts created by this user
        var userPosts = await _context.Posts
            .Where(p => p.UserId == user.Id)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        // Create the ProfileViewModel
        var model = new ProfileViewModel
        {
            User = user,
            Posts = userPosts
        };

        // Pass the ViewModel to the view
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int postId)
    {
        // Fetch the post from the database
        var post = _context.Posts.FirstOrDefault(p => p.PostId == postId);

        if (post == null)
        {
            return NotFound();
        }

        // Optional: Only allow the post owner to delete
        var userId = _userManager.GetUserId(User);
        if (post.UserId != userId)
        {
            return Forbid();
        }

        _context.Posts.Remove(post);
        _context.SaveChanges();

        // Redirect back to profile page
        return RedirectToAction("Profile", "Profile");
    }

}