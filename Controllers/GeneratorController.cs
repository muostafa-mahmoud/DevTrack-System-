using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevTrackSystem.Services;

namespace DevTrackSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GeneratorController : Controller
    {
        private readonly ITrackGenerationService _trackService;

        public GeneratorController(ITrackGenerationService trackService)
        {
            _trackService = trackService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Generate(string topic, string targetLevel)
        {
            if (string.IsNullOrEmpty(topic)) return Json(new { success = false, message = "Topic is required" });

            try
            {
                var track = await _trackService.GenerateFullTrackAsync(topic, targetLevel);
                return Json(new { success = true, trackSlug = track.Slug, trackId = track.Id });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
