using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Gamesapp2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using Gamesapp2.Data;

namespace Gamesapp2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController (
    
        ILogger<HomeController> logger,
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)  // <-- inject here
        {
            _logger = logger;
            _context = context;
            _userManager = userManager; // <-- assign to field
        }
    

public IActionResult Index()
    {
        var user = _userManager.GetUserAsync(User).Result;
        if (user == null)
            return Challenge();

        // Gather all posts
        var posts = _context.Posts
                            .Include(p => p.User)
                            .OrderByDescending(p => p.CreatedAt)
                            .ToList();

        // Gather friends for the user
        var friends = _context.Friends
                              .Where(f => f.UserId == user.Id)
                              .Include(f => f.Friend)
                              .ToList();

        // Construct view model
        var vm = new ProfileViewModel
        {
            User = user,
            Posts = posts,
            Friends = friends
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult CreatePost(string content, IFormFile? imageFile)
    {
        if (string.IsNullOrWhiteSpace(content))
            return RedirectToAction("Index");

        string imagePath = null;

        if (imageFile != null && imageFile.Length > 0)
        {
            // Make a folder for storing images
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Unique filename
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            imagePath = "/images/" + fileName;   // Store relative URL
        }



        var post = new Post
        {
            Content = content,
            CreatedAt = DateTime.UtcNow,
            UserId = _userManager.GetUserId(User),
            ImagePath = imagePath
        };

        _context.Posts.Add(post);
        _context.SaveChanges();

        return RedirectToAction("Index");  // this fixes the redirect
    }


public IActionResult Profile()
{
    // Get the currently logged-in user
    var user = _userManager.GetUserAsync(User).Result;
    if (user == null)
        return Challenge(); // redirect to login

    // Gather posts for the user
    var posts = _context.Posts
                        .Where(p => p.UserId == user.Id)
                        .Include(p => p.User) // eager-load the user
                        .OrderByDescending(p => p.CreatedAt)
                        .ToList();

    // Gather friends for the user
    var friends = _context.Friends
                          .Where(f => f.UserId == user.Id)
                          .Include(f => f.Friend) // eager-load Friend navigation
                          .ToList();

    // Construct the view model
    var vm = new ProfileViewModel
    {
        User = user,
        Posts = posts,
        Friends = friends
    };

    // Set page title
    ViewData["Title"] = $"{user.UserName} - Total Posts: {posts.Count}";

    // Return the view model
    return View(vm);
}

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}



