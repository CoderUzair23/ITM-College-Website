using ITMCollege.Data;
using ITMCollege.Models;
using ITMCollege.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Controllers
{
    /// <summary>Admin panel controller — all actions require authentication.</summary>
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AdminController(ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ── Auth ──────────────────────────────────────────────────────────────

        /// <summary>Displays the admin login form.</summary>
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Dashboard");
            ViewBag.ReturnUrl = returnUrl;
            return View(new AdminLoginViewModel());
        }

        /// <summary>Authenticates admin credentials and signs in.</summary>
        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
                return LocalRedirect(returnUrl ?? Url.Action("Dashboard")!);

            ModelState.AddModelError(string.Empty, "Invalid login credentials.");
            return View(model);
        }

        /// <summary>Signs out the current admin user.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // ── Dashboard ─────────────────────────────────────────────────────────

        /// <summary>Admin dashboard showing summary statistics.</summary>
        public async Task<IActionResult> Dashboard()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalStudents          = await _db.Students.CountAsync(),
                PendingAdmissions      = await _db.Students.CountAsync(s => s.Status == AdmissionStatus.Pending),
                AcceptedAdmissions     = await _db.Students.CountAsync(s => s.Status == AdmissionStatus.Accepted),
                RejectedAdmissions     = await _db.Students.CountAsync(s => s.Status == AdmissionStatus.Rejected),
                TotalCourses           = await _db.Courses.CountAsync(),
                TotalDepartments       = await _db.Departments.CountAsync(),
                TotalFaculty           = await _db.Faculties.CountAsync(),
                TotalFeedbacks         = await _db.Feedbacks.CountAsync(),
                TotalRegisteredStudents= await _db.RegisteredStudents.CountAsync(),
                TotalEvents            = await _db.Events.CountAsync(),
                TotalAchievements      = await _db.Achievements.CountAsync()
            };
            return View(vm);
        }

        // ── Admissions ────────────────────────────────────────────────────────

        /// <summary>Lists all admission applications with filtering by status.</summary>
        public async Task<IActionResult> ManageAdmissions(string? status)
        {
            var query = _db.Students.AsQueryable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<AdmissionStatus>(status, out var s))
                query = query.Where(st => st.Status == s);

            ViewBag.CurrentStatus = status;
            return View(await query.OrderByDescending(st => st.CreatedAt).ToListAsync());
        }

        /// <summary>Changes admission status for a student (Pending/Accepted/Rejected).</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(string id, string status)
        {
            var student = await _db.Students.FindAsync(id);
            if (student == null) return NotFound();

            if (Enum.TryParse<AdmissionStatus>(status, out var newStatus))
            {
                student.Status = newStatus;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Status updated to {newStatus} for {student.Name}.";
            }
            return RedirectToAction("ManageAdmissions");
        }

        // ── Events ────────────────────────────────────────────────────────────

        /// <summary>Lists all events for admin management.</summary>
        public async Task<IActionResult> ManageEvents()
            => View(await _db.Events.OrderByDescending(e => e.EventDate).ToListAsync());

        /// <summary>Shows create event form.</summary>
        public IActionResult CreateEvent() => View(new Event());

        /// <summary>Saves a new event.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(Event model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Events.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Event created successfully.";
            return RedirectToAction("ManageEvents");
        }

        /// <summary>Shows edit form for an existing event.</summary>
        public async Task<IActionResult> EditEvent(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        /// <summary>Saves changes to an existing event.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(Event model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Events.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Event updated successfully.";
            return RedirectToAction("ManageEvents");
        }

        /// <summary>Deletes an event by ID.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev != null) { _db.Events.Remove(ev); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Event deleted.";
            return RedirectToAction("ManageEvents");
        }

        // ── Achievements ──────────────────────────────────────────────────────

        /// <summary>Lists all achievements for admin management.</summary>
        public async Task<IActionResult> ManageAchievements()
            => View(await _db.Achievements.OrderByDescending(a => a.Date).ToListAsync());

        /// <summary>Shows create achievement form.</summary>
        public IActionResult CreateAchievement() => View(new Achievement());

        /// <summary>Saves a new achievement.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAchievement(Achievement model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Achievements.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Achievement added successfully.";
            return RedirectToAction("ManageAchievements");
        }

        /// <summary>Shows edit form for an achievement.</summary>
        public async Task<IActionResult> EditAchievement(int id)
        {
            var a = await _db.Achievements.FindAsync(id);
            if (a == null) return NotFound();
            return View(a);
        }

        /// <summary>Saves changes to an achievement.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAchievement(Achievement model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Achievements.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Achievement updated.";
            return RedirectToAction("ManageAchievements");
        }

        /// <summary>Deletes an achievement.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAchievement(int id)
        {
            var a = await _db.Achievements.FindAsync(id);
            if (a != null) { _db.Achievements.Remove(a); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Achievement deleted.";
            return RedirectToAction("ManageAchievements");
        }

        // ── Courses ───────────────────────────────────────────────────────────

        /// <summary>Lists all courses for admin management.</summary>
        public async Task<IActionResult> ManageCourses()
            => View(await _db.Courses.OrderBy(c => c.CourseName).ToListAsync());

        /// <summary>Shows create course form.</summary>
        public IActionResult CreateCourse() => View(new Course());

        /// <summary>Saves a new course.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course model)
        {
            if (!ModelState.IsValid) return View(model);
            model.CreatedAt = DateTime.Now;
            _db.Courses.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Course created.";
            return RedirectToAction("ManageCourses");
        }

        /// <summary>Shows edit form for a course.</summary>
        public async Task<IActionResult> EditCourse(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        /// <summary>Saves changes to a course.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(Course model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Courses.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Course updated.";
            return RedirectToAction("ManageCourses");
        }

        /// <summary>Deletes a course.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c != null) { _db.Courses.Remove(c); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Course deleted.";
            return RedirectToAction("ManageCourses");
        }

        // ── Departments ───────────────────────────────────────────────────────

        /// <summary>Lists all departments for admin management.</summary>
        public async Task<IActionResult> ManageDepartments()
            => View(await _db.Departments.Include(d => d.Faculties).OrderBy(d => d.DepartmentName).ToListAsync());

        /// <summary>Shows create department form.</summary>
        public IActionResult CreateDepartment() => View(new Department());

        /// <summary>Saves a new department.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartment(Department model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Departments.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Department created.";
            return RedirectToAction("ManageDepartments");
        }

        /// <summary>Shows edit form for a department.</summary>
        public async Task<IActionResult> EditDepartment(int id)
        {
            var d = await _db.Departments.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }

        /// <summary>Saves changes to a department.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartment(Department model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Departments.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Department updated.";
            return RedirectToAction("ManageDepartments");
        }

        /// <summary>Deletes a department.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var d = await _db.Departments.FindAsync(id);
            if (d != null) { _db.Departments.Remove(d); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Department deleted.";
            return RedirectToAction("ManageDepartments");
        }

        // ── Faculty ───────────────────────────────────────────────────────────

        /// <summary>Lists all faculty for admin management.</summary>
        public async Task<IActionResult> ManageFaculty()
            => View(await _db.Faculties.Include(f => f.Department).OrderBy(f => f.Name).ToListAsync());

        /// <summary>Shows create faculty form.</summary>
        public async Task<IActionResult> CreateFaculty()
        {
            ViewBag.Departments = new SelectList(await _db.Departments.ToListAsync(), "DepartmentId", "DepartmentName");
            return View(new Faculty());
        }

        /// <summary>Saves a new faculty member with optional image upload.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFaculty(Faculty model, IFormFile? profileImageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(await _db.Departments.ToListAsync(), "DepartmentId", "DepartmentName");
                return View(model);
            }

            if (profileImageFile != null && profileImageFile.Length > 0)
                model.ProfileImage = await SaveImageAsync(profileImageFile, "faculty");

            _db.Faculties.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Faculty member added.";
            return RedirectToAction("ManageFaculty");
        }

        /// <summary>Shows edit form for a faculty member.</summary>
        public async Task<IActionResult> EditFaculty(int id)
        {
            var f = await _db.Faculties.FindAsync(id);
            if (f == null) return NotFound();
            ViewBag.Departments = new SelectList(await _db.Departments.ToListAsync(), "DepartmentId", "DepartmentName", f.DepartmentId);
            return View(f);
        }

        /// <summary>Saves changes to a faculty member.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFaculty(Faculty model, IFormFile? profileImageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(await _db.Departments.ToListAsync(), "DepartmentId", "DepartmentName", model.DepartmentId);
                return View(model);
            }

            if (profileImageFile != null && profileImageFile.Length > 0)
                model.ProfileImage = await SaveImageAsync(profileImageFile, "faculty");

            _db.Faculties.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Faculty member updated.";
            return RedirectToAction("ManageFaculty");
        }

        /// <summary>Deletes a faculty member.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFaculty(int id)
        {
            var f = await _db.Faculties.FindAsync(id);
            if (f != null) { _db.Faculties.Remove(f); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Faculty member deleted.";
            return RedirectToAction("ManageFaculty");
        }

        // ── Facilities ────────────────────────────────────────────────────────

        /// <summary>Lists all facilities for admin management.</summary>
        public async Task<IActionResult> ManageFacilities()
            => View(await _db.Facilities.OrderBy(f => f.FacilityName).ToListAsync());

        /// <summary>Shows create facility form.</summary>
        public IActionResult CreateFacility() => View(new Facility());

        /// <summary>Saves a new facility with optional image upload.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFacility(Facility model, IFormFile? facilityImageFile)
        {
            if (!ModelState.IsValid) return View(model);
            if (facilityImageFile != null && facilityImageFile.Length > 0)
                model.ImageUrl = await SaveImageAsync(facilityImageFile, "facilities");
            _db.Facilities.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Facility added.";
            return RedirectToAction("ManageFacilities");
        }

        /// <summary>Shows edit form for a facility.</summary>
        public async Task<IActionResult> EditFacility(int id)
        {
            var f = await _db.Facilities.FindAsync(id);
            if (f == null) return NotFound();
            return View(f);
        }

        /// <summary>Saves changes to a facility.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFacility(Facility model, IFormFile? facilityImageFile)
        {
            if (!ModelState.IsValid) return View(model);
            if (facilityImageFile != null && facilityImageFile.Length > 0)
                model.ImageUrl = await SaveImageAsync(facilityImageFile, "facilities");
            _db.Facilities.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Facility updated.";
            return RedirectToAction("ManageFacilities");
        }

        /// <summary>Deletes a facility.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFacility(int id)
        {
            var f = await _db.Facilities.FindAsync(id);
            if (f != null) { _db.Facilities.Remove(f); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Facility deleted.";
            return RedirectToAction("ManageFacilities");
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>Saves an uploaded image to wwwroot/images/{folder} and returns path.</summary>
        private async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folder);
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(uploads, fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/{folder}/{fileName}";
        }
    }
}
