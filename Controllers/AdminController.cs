using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using DevTrackSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Text;

namespace DevTrackSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<ApplicationUser> userManager,
                               RoleManager<IdentityRole> roleManager,
                               ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch all data from your ApplicationDbContext
            var users = await _userManager.Users.ToListAsync();
            var tracks = await _context.Tracks.ToListAsync();
            var userTracks = await _context.UserTracks.Include(ut => ut.Track).ToListAsync();

            // Populate ViewBags for the Index view
            ViewBag.Users = users;
            ViewBag.Tracks = tracks;
            ViewBag.UserTracks = userTracks;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EnrollUser(string name, string email, string password)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["AdminError"] = "All fields are required.";
                return RedirectToAction("Index");
            }

            var user = new ApplicationUser { UserName = email, Email = email, Name = name, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Student");
                TempData["AdminSuccess"] = $"User {name} enrolled successfully.";
            }
            else
            {
                // Capture Identity errors (like password complexity)
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                TempData["AdminError"] = $"Enrollment failed: {errors}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> MakeAdmin(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                if (!await _roleManager.RoleExistsAsync("Admin"))
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));

                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["AdminSuccess"] = $"{user.Name} promoted to Admin.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
                TempData["AdminSuccess"] = "User deleted successfully.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ExportData()
        {
            var users = _userManager.Users.ToList();
            var csv = new StringBuilder();
            csv.AppendLine("Name,Email,EmailConfirmed");

            foreach (var u in users)
            {
                csv.AppendLine($"{u.Name},{u.Email},{u.EmailConfirmed}");
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "DevTrack_Users.csv");
        }
    }
}