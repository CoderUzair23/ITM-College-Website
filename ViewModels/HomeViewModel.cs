using ITMCollege.Models;

namespace ITMCollege.ViewModels
{
    /// <summary>ViewModel for the Home page, aggregating events, achievements, courses and merit list.</summary>
    public class HomeViewModel
    {
        public List<Event> UpcomingEvents { get; set; } = new();
        public List<Achievement> Achievements { get; set; } = new();
        public List<Course> LatestCourses { get; set; } = new();
        public List<Student> MeritList { get; set; } = new();
    }
}
