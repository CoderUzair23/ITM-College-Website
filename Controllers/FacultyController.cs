using ITMCollege.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Manages faculty listing grouped by department and individual profiles.</summary>
    public class FacultyController : Controller
    {
        private readonly ApplicationDbContext _db;
        public FacultyController(ApplicationDbContext db) { _db = db; }

        /// <summary>Lists all faculty members grouped by department.</summary>
        public async Task<IActionResult> Index()
        {
            var faculties = await _db.Faculties
                .Include(f => f.Department)
                .OrderBy(f => f.Department!.DepartmentName)
                .ThenBy(f => f.Name)
                .ToListAsync();
            return View(faculties);
        }

        /// <summary>Shows a faculty member's full profile.</summary>
        /// <param name="id">Faculty primary key.</param>
        public async Task<IActionResult> Details(int id)
        {
            var faculty = await _db.Faculties
                .Include(f => f.Department)
                .FirstOrDefaultAsync(f => f.FacultyId == id);

            if (faculty == null) return NotFound();
            return View(faculty);
        }
    }
}
