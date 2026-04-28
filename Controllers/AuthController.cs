using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Models;
using System.Threading.Tasks;

namespace DevTrackSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(email, password, false, false);
                if (result.Succeeded)
                {
                    // If login succeeds, check if survey done, if not -> redirect to Assessment
                    return RedirectToAction("Index", "Dashboard"); 
                }
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();
        [HttpPost]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = email, Email = email, Name = name };

                // 1. Create the user
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // 2. Assign default "Student" role
                    // Make sure "Student" role exists in your DB via the Seeder we discussed
                    await _userManager.AddToRoleAsync(user, "Student");

                    // 3. Sign in and redirect
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Assessment");
                }

                // 4. Capture errors (Password too short, email exists, etc.)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
