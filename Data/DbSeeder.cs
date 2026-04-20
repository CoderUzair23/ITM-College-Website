using ITMCollege.Data;
using ITMCollege.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege
{
    /// <summary>Seeds initial data for departments, courses, facilities, events, achievements, and admin user.</summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var db          = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            await db.Database.MigrateAsync();

            // ── Admin User ──────────────────────────────────────────────────
            const string adminEmail    = "admin@itm.edu";
            const string adminPassword = "Admin@123";

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email    = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // ── Departments ─────────────────────────────────────────────────
            if (!db.Departments.Any())
            {
                db.Departments.AddRange(
                    new Department { DepartmentName = "Chemistry",    Description = "Study of matter, its properties, and the changes it undergoes." },
                    new Department { DepartmentName = "French",       Description = "French language, literature, and cultural studies." },
                    new Department { DepartmentName = "Economics",    Description = "Analysis of production, distribution, and consumption of goods." },
                    new Department { DepartmentName = "Psychology",   Description = "Scientific study of human behaviour and mental processes." },
                    new Department { DepartmentName = "Geology",      Description = "Earth sciences including rocks, minerals, and natural history." },
                    new Department { DepartmentName = "Mathematics",  Description = "Pure and applied mathematics covering algebra, calculus, and statistics." }
                );
                await db.SaveChangesAsync();
            }

            // ── Courses ─────────────────────────────────────────────────────
            if (!db.Courses.Any())
            {
                db.Courses.AddRange(
                    new Course { CourseName = "B.Sc. Chemistry",     Description = "Three-year undergraduate programme covering organic, inorganic, and physical chemistry.", Duration = "3 Years", Eligibility = "10+2 with Science (PCM/PCB)", CreatedAt = DateTime.Now.AddDays(-90) },
                    new Course { CourseName = "B.A. Economics",      Description = "Comprehensive study of micro and macroeconomics, statistics, and economic policy.", Duration = "3 Years", Eligibility = "10+2 (Any Stream)", CreatedAt = DateTime.Now.AddDays(-80) },
                    new Course { CourseName = "B.A. Psychology",     Description = "Study of human behaviour, cognitive processes, and psychological assessment.", Duration = "3 Years", Eligibility = "10+2 (Any Stream)", CreatedAt = DateTime.Now.AddDays(-70) },
                    new Course { CourseName = "M.Sc. Mathematics",   Description = "Advanced postgraduate programme in pure and applied mathematics.", Duration = "2 Years", Eligibility = "B.Sc. Mathematics (50%)", CreatedAt = DateTime.Now.AddDays(-30) },
                    new Course { CourseName = "Diploma in French",   Description = "Intensive French language and communication skills diploma programme.", Duration = "1 Year", Eligibility = "10+2 (Any Stream)", CreatedAt = DateTime.Now.AddDays(-10) }
                );
                await db.SaveChangesAsync();
            }

            // ── Facilities ──────────────────────────────────────────────────
            if (!db.Facilities.Any())
            {
                db.Facilities.AddRange(
                    new Facility { FacilityName = "Library",           Description = "A vast collection of over 50,000 books, journals, and digital resources available to all students.", ImageUrl = "/images/facilities/library.jpg" },
                    new Facility { FacilityName = "Canteen",           Description = "Hygienic and affordable food court serving students, staff, and visitors all day.", ImageUrl = "/images/facilities/canteen.jpg" },
                    new Facility { FacilityName = "Hostel",            Description = "Separate boys' and girls' hostels with modern amenities, 24/7 security, and Wi-Fi.", ImageUrl = "/images/facilities/hostel.jpg" },
                    new Facility { FacilityName = "Placement Center",  Description = "Dedicated placement cell connecting students with top recruiters and career opportunities.", ImageUrl = "/images/facilities/placement.jpg" },
                    new Facility { FacilityName = "Gymkhana",          Description = "State-of-the-art sports complex with indoor and outdoor facilities for all major sports.", ImageUrl = "/images/facilities/gymkhana.jpg" },
                    new Facility { FacilityName = "Admin Office",      Description = "Central administrative hub handling admissions, records, and student services.", ImageUrl = "/images/facilities/admin.jpg" }
                );
                await db.SaveChangesAsync();
            }

            // ── Events ──────────────────────────────────────────────────────
            if (!db.Events.Any())
            {
                db.Events.AddRange(
                    new Event { Title = "Annual Science Exhibition",   Description = "Showcase your scientific projects and inventions to industry experts and faculty.", EventDate = DateTime.Today.AddDays(15),  ImageUrl = "/images/events/science.jpg" },
                    new Event { Title = "Cultural Fest 2024",          Description = "Three-day cultural extravaganza with music, dance, drama, and art competitions.", EventDate = DateTime.Today.AddDays(30),  ImageUrl = "/images/events/cultural.jpg" },
                    new Event { Title = "National Seminar on AI",      Description = "Eminent speakers from leading institutions discuss Artificial Intelligence and its future.", EventDate = DateTime.Today.AddDays(45),  ImageUrl = "/images/events/seminar.jpg" },
                    new Event { Title = "Sports Day 2024",             Description = "Annual sports meet celebrating athletic talent across all disciplines.", EventDate = DateTime.Today.AddDays(60),  ImageUrl = "/images/events/sports.jpg" }
                );
                await db.SaveChangesAsync();
            }

            // ── Achievements ─────────────────────────────────────────────────
            if (!db.Achievements.Any())
            {
                db.Achievements.AddRange(
                    new Achievement { Title = "NAAC 'A+' Accreditation",     Description = "ITM College awarded prestigious NAAC 'A+' accreditation for academic excellence and infrastructure.", Date = new DateTime(2023, 6, 15) },
                    new Achievement { Title = "Best College Award",           Description = "Recognised as the Best Arts & Science College in the state by the Higher Education Department.", Date = new DateTime(2023, 11, 20) },
                    new Achievement { Title = "100% Placement Record",        Description = "All final-year eligible students placed in reputed organisations across various sectors.", Date = new DateTime(2024, 3, 10) }
                );
                await db.SaveChangesAsync();
            }

            // ── Faculty (sample) ─────────────────────────────────────────────
            if (!db.Faculties.Any())
            {
                var depts = db.Departments.ToDictionary(d => d.DepartmentName, d => d.DepartmentId);
                db.Faculties.AddRange(
                    new Faculty { Name = "Dr. Priya Sharma",    Designation = "Professor & Head",  Qualification = "Ph.D. Chemistry, IIT Delhi",    DepartmentId = depts["Chemistry"],   ProfileImage = "/pictures/Dr. Priya Sharma.jpg" },
                    new Faculty { Name = "Prof. Rakesh Jain",   Designation = "Associate Professor",Qualification = "M.Sc. Mathematics, DU",         DepartmentId = depts["Mathematics"], ProfileImage = "/pictures/Prof. Rakesh Jain.jpg" },
                    new Faculty { Name = "Dr. Anjali Mehta",    Designation = "Assistant Professor",Qualification = "Ph.D. Psychology, IGNOU",       DepartmentId = depts["Psychology"],  ProfileImage = "/pictures/Dr. Anjali Mehta.jpg" },
                    new Faculty { Name = "Prof. Sophie Dupont", Designation = "Senior Lecturer",    Qualification = "M.A. French Literature, Paris",  DepartmentId = depts["French"],      ProfileImage = "/pictures/Prof. Sophie Dupont.jpg" },
                    new Faculty { Name = "Dr. Suresh Kumar",    Designation = "Professor",          Qualification = "Ph.D. Economics, JNU",           DepartmentId = depts["Economics"],   ProfileImage = "/pictures/Dr. Suresh Kumar.jpg" },
                    new Faculty { Name = "Dr. Meera Pillai",    Designation = "Assistant Professor",Qualification = "Ph.D. Geology, BHU",             DepartmentId = depts["Geology"],     ProfileImage = "/pictures/Dr. Meera Pillai.jpg" }
                );
                await db.SaveChangesAsync();
            }

            var existingFaculties = await db.Faculties.Where(f => f.ProfileImage == "/images/faculty/default.png").ToListAsync();
            var picturesPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pictures");
            foreach (var faculty in existingFaculties)
            {
                var pictureName = $"{faculty.Name}.jpg";
                faculty.ProfileImage = $"/pictures/{pictureName}";
            }
            if (existingFaculties.Any())
            {
                await db.SaveChangesAsync();
            }
        }
    }
}
