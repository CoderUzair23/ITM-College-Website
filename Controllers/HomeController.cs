using ITMCollege.Data;
using ITMCollege.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Handles public-facing Home page and About page.</summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>Renders the Home page with events, achievements, latest courses and merit list.</summary>
        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                UpcomingEvents = await _db.Events
                    .Where(e => e.EventDate >= DateTime.Today)
                    .OrderBy(e => e.EventDate)
                    .Take(4)
                    .ToListAsync(),

                Achievements = await _db.Achievements
                    .OrderByDescending(a => a.Date)
                    .Take(3)
                    .ToListAsync(),

                LatestCourses = await _db.Courses
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(3)
                    .ToListAsync(),

                MeritList = await _db.Students
                    .Where(s => s.Status == Models.AdmissionStatus.Accepted)
                    .OrderBy(s => s.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(vm);
        }

        /// <summary>Renders the About page with college introduction.</summary>
        public IActionResult About() => View();

        /// <summary>Renders the privacy policy page.</summary>
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
