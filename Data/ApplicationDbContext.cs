using ITMCollege.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ITMCollege.Data
{
    /// <summary>Main EF Core database context with Identity integration.</summary>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<AcademicRecord> AcademicRecords { get; set; }
        public DbSet<SportsDetail> SportsDetails { get; set; }
        public DbSet<SubjectSelection> SubjectSelections { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<RegisteredStudent> RegisteredStudents { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Student -> AcademicRecord (1-to-1)
            builder.Entity<Student>()
                .HasOne(s => s.AcademicRecord)
                .WithOne(a => a.Student)
                .HasForeignKey<AcademicRecord>(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student -> SportsDetail (1-to-1)
            builder.Entity<Student>()
                .HasOne(s => s.SportsDetail)
                .WithOne(sp => sp.Student)
                .HasForeignKey<SportsDetail>(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Student -> SubjectSelection (1-to-1)
            builder.Entity<Student>()
                .HasOne(s => s.SubjectSelection)
                .WithOne(sub => sub.Student)
                .HasForeignKey<SubjectSelection>(sub => sub.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Faculty -> Department (many-to-1)
            builder.Entity<Faculty>()
                .HasOne(f => f.Department)
                .WithMany(d => d.Faculties)
                .HasForeignKey(f => f.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Decimal precision
            builder.Entity<AcademicRecord>()
                .Property(a => a.MarksSecured).HasPrecision(10, 2);
            builder.Entity<AcademicRecord>()
                .Property(a => a.OutOf).HasPrecision(10, 2);
        }
    }
}
