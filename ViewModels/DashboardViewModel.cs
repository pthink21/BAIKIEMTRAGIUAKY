namespace CourseRegistration.ViewModels;

public class DashboardViewModel
{
    public int TotalCourses { get; set; }
    public int TotalStudents { get; set; }
    public int TotalEnrollments { get; set; }
    public int TotalCategories { get; set; }
    public int TotalCredits { get; set; }
    public IEnumerable<CategoryStatistic> CategoryStatistics { get; set; } = new List<CategoryStatistic>();
    public IEnumerable<TopCourse> TopCourses { get; set; } = new List<TopCourse>();
    public IEnumerable<RecentEnrollment> RecentEnrollments { get; set; } = new List<RecentEnrollment>();
}

public class CategoryStatistic
{
    public string CategoryName { get; set; } = string.Empty;
    public int CourseCount { get; set; }
}

public class TopCourse
{
    public string CourseName { get; set; } = string.Empty;
    public string Lecturer { get; set; } = string.Empty;
    public int EnrollmentCount { get; set; }
}

public class RecentEnrollment
{
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public DateTime EnrollDate { get; set; }
}
