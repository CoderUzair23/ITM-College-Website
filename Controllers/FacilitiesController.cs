using ITMCollege.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Displays all college facilities with images.</summary>
    public class FacilitiesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public FacilitiesController(ApplicationDbContext db) { _db = db; }

        /// <summary>Lists all college facilities.</summary>
        public async Task<IActionResult> Index()
        {
            var facilities = await _db.Facilities.OrderBy(f => f.FacilityName).ToListAsync();
            return View(facilities);
        }
    }
}
