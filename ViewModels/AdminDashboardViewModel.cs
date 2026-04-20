namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for the Admin Dashboard summary statistics.</summary>
    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int PendingAdmissions { get; set; }
        public int AcceptedAdmissions { get; set; }
        public int RejectedAdmissions { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalFeedbacks { get; set; }
        public int TotalRegisteredStudents { get; set; }
        public int TotalEvents { get; set; }
        public int TotalAchievements { get; set; }
    }
}
