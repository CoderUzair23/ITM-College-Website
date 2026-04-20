using ITMCollege.Data;
using ITMCollege.Models;
using ITMCollege.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Manages the multi-step online admission workflow.</summary>
    public class AdmissionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdmissionController(ApplicationDbContext db) { _db = db; }

        /// <summary>Shows the admission application form (Step 1).</summary>
        public IActionResult Index() => View(new AdmissionViewModel());

        /// <summary>Processes the submitted admission form and saves a new application.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(AdmissionViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            // Generate unique admission ID
            string uniqueId;
            do
            {
                uniqueId = $"ITM-{DateTime.Now.Year}-{Random.Shared.Next(10000, 99999)}";
            } while (await _db.Students.AnyAsync(s => s.StudentId == uniqueId));

            var student = new Student
            {
                StudentId       = uniqueId,
                Name            = model.Name,
                FatherName      = model.FatherName,
                MotherName      = model.MotherName,
                DateOfBirth     = model.DateOfBirth,
                Gender          = model.Gender,
                ResidentialAddress = model.ResidentialAddress,
                PermanentAddress   = model.PermanentAddress,
                AdmissionFor    = model.AdmissionFor,
                Status          = AdmissionStatus.Pending,
                CreatedAt       = DateTime.Now
            };

            var academic = new AcademicRecord
            {
                StudentId        = uniqueId,
                University       = model.University,
                EnrollmentNumber = model.EnrollmentNumber,
                Center           = model.Center,
                Stream           = model.Stream,
                Field            = model.Field,
                MarksSecured     = model.MarksSecured,
                OutOf            = model.OutOf,
                ClassObtained    = model.ClassObtained
            };

            _db.Students.Add(student);
            _db.AcademicRecords.Add(academic);

            if (!string.IsNullOrWhiteSpace(model.SportName))
            {
                _db.SportsDetails.Add(new SportsDetail
                {
                    StudentId   = uniqueId,
                    SportName   = model.SportName,
                    Achievement = model.SportAchievement ?? string.Empty
                });
            }

            await _db.SaveChangesAsync();

            TempData["AdmissionId"] = uniqueId;
            TempData["Success"] = $"Application submitted! Your Admission ID is {uniqueId}. Please save it to check your status.";
            return RedirectToAction("Confirmation");
        }

        /// <summary>Displays admission confirmation with generated unique ID.</summary>
        public IActionResult Confirmation()
        {
            ViewBag.AdmissionId = TempData["AdmissionId"];
            ViewBag.Success     = TempData["Success"];
            return View();
        }

        /// <summary>Allows students to check their admission status using their unique ID.</summary>
        /// <param name="uniqueId">The student's admission ID (optional query).</param>
        public async Task<IActionResult> Status(string? uniqueId)
        {
            if (string.IsNullOrWhiteSpace(uniqueId)) return View((Student?)null);

            var student = await _db.Students
                .Include(s => s.AcademicRecord)
                .Include(s => s.SportsDetail)
                .Include(s => s.SubjectSelection)
                .FirstOrDefaultAsync(s => s.StudentId == uniqueId);

            if (student == null)
                TempData["Error"] = "No application found with that ID.";

            return View(student);
        }

        /// <summary>Shows subject selection form for students whose admission has been Accepted.</summary>
        /// <param name="uniqueId">The student's admission ID.</param>
        public async Task<IActionResult> Proceed(string uniqueId)
        {
            var student = await _db.Students.FindAsync(uniqueId);
            if (student == null) return NotFound();

            if (student.Status != AdmissionStatus.Accepted)
            {
                TempData["Error"] = "You can only proceed after your admission is accepted.";
                return RedirectToAction("Status", new { uniqueId });
            }

            if (student.SubjectSelection != null)
            {
                TempData["Info"] = "You have already submitted your subject selection.";
                return RedirectToAction("PrintForm", new { uniqueId });
            }

            var vm = new SubjectSelectionViewModel { StudentId = uniqueId };
            return View(vm);
        }

        /// <summary>Saves subject selection for an accepted student.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSubjects(SubjectSelectionViewModel model)
        {
            if (!ModelState.IsValid) return View("Proceed", model);

            var student = await _db.Students.FindAsync(model.StudentId);
            if (student == null) return NotFound();

            _db.SubjectSelections.Add(new SubjectSelection
            {
                StudentId          = model.StudentId,
                SpecializedSubject = model.SpecializedSubject,
                OptionalSubject    = model.OptionalSubject
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Subject selection saved! You can now print your admission form.";
            return RedirectToAction("PrintForm", new { uniqueId = model.StudentId });
        }

        /// <summary>Renders a printer-friendly admission form for the student.</summary>
        /// <param name="uniqueId">The student's admission ID.</param>
        public async Task<IActionResult> PrintForm(string uniqueId)
        {
            var student = await _db.Students
                .Include(s => s.AcademicRecord)
                .Include(s => s.SportsDetail)
                .Include(s => s.SubjectSelection)
                .FirstOrDefaultAsync(s => s.StudentId == uniqueId);

            if (student == null) return NotFound();
            return View(student);
        }
    }
}
