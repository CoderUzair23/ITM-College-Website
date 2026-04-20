using ITMCollege.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Manages public department listing and detail pages with faculty.</summary>
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DepartmentsController(ApplicationDbContext db) { _db = db; }

        /// <summary>Lists all college departments.</summary>
        public async Task<IActionResult> Index()
        {
            var departments = await _db.Departments
                .Include(d => d.Faculties)
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
            return View(departments);
        }

        /// <summary>Shows a department's details along with all its faculty members.</summary>
        /// <param name="id">Department primary key.</param>
        public async Task<IActionResult> Details(int id)
        {
            var dept = await _db.Departments
                .Include(d => d.Faculties)
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (dept == null) return NotFound();
            return View(dept);
        }
    }
}
