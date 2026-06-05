using CourseRegistration.Models;

namespace CourseRegistration.ViewModels;

public class CourseListViewModel
{
    public IEnumerable<Course> Courses { get; set; } = new List<Course>();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public string? SearchTerm { get; set; }
    public HashSet<int> EnrolledCourseIds { get; set; } = new();
}
