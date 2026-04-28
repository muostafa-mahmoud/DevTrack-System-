using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DevTrackSystem.Services;
using DevTrackSystem.Models;
using System.Threading.Tasks;

namespace DevTrackSystem.Controllers
{
    [Authorize]
    public class CertificationController : Controller
    {
        private readonly IProgressService _progressService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CertificationController(IProgressService progressService, UserManager<ApplicationUser> userManager)
        {
            _progressService = progressService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            
            var progress = await _progressService.CalculateUserProgressAsync(user.Id);
            
            if (progress < 99.0)
            {
                ViewBag.CanCertify = false;
                ViewBag.Progress = progress;
                return View(user);
            }

            ViewBag.CanCertify = true;
            return View(user);
        }
    }
}
