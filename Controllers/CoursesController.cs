using ITMCollege.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Manages public course listing and detail pages.</summary>
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CoursesController(ApplicationDbContext db) { _db = db; }

        /// <summary>Lists all available courses.</summary>
        public async Task<IActionResult> Index()
        {
            var courses = await _db.Courses.OrderBy(c => c.CourseName).ToListAsync();
            return View(courses);
        }

        /// <summary>Shows full details for a specific course.</summary>
        /// <param name="id">Course primary key.</param>
        public async Task<IActionResult> Details(int id)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }
    }
}
