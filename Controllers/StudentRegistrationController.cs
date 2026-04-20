using ITMCollege.Data;
using ITMCollege.Models;
using ITMCollege.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Manages student self-registration portal and dashboard.</summary>
    public class StudentRegistrationController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StudentRegistrationController(ApplicationDbContext db) { _db = db; }

        /// <summary>Shows the student portal registration form.</summary>
        public IActionResult Index() => View(new RegisteredStudentViewModel());

        /// <summary>Processes student portal registration; rejects duplicate IDs.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisteredStudentViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            bool exists = await _db.RegisteredStudents
                .AnyAsync(r => r.RegistrationId == model.RegistrationId);

            if (exists)
            {
                ModelState.AddModelError("RegistrationId", "This ID is already registered. Please use your assigned Student ID.");
                return View("Index", model);
            }

            _db.RegisteredStudents.Add(new RegisteredStudent
            {
                RegistrationId = model.RegistrationId,
                Name           = model.Name,
                Email          = model.Email,
                Phone          = model.Phone,
                IsRegistered   = true,
                RegisteredAt   = DateTime.Now
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Registration successful! Welcome to the ITM Student Portal.";
            return RedirectToAction("Dashboard", new { registrationId = model.RegistrationId });
        }

        /// <summary>Shows the student portal dashboard with updates, notices, and timetable.</summary>
        /// <param name="registrationId">Unique student registration ID.</param>
        public async Task<IActionResult> Dashboard(string registrationId)
        {
            var student = await _db.RegisteredStudents
                .FirstOrDefaultAsync(r => r.RegistrationId == registrationId);

            if (student == null)
            {
                TempData["Error"] = "Student not found. Please register first.";
                return RedirectToAction("Index");
            }

            return View(student);
        }
    }
}
