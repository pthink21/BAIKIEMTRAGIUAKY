using CourseRegistration.Data;
using CourseRegistration.Models;
using CourseRegistration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
[Route("admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet("")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var totalCourses = await _context.Courses.CountAsync();
        var totalCategories = await _context.Categories.CountAsync();
        var totalEnrollments = await _context.Enrollments.CountAsync();
        var totalCredits = await _context.Courses.SumAsync(c => (int?)c.Credits) ?? 0;

        var students = await _userManager.GetUsersInRoleAsync(DbSeeder.StudentRole);
        var totalStudents = students.Count;

        var categoryStats = await _context.Categories
            .Select(c => new CategoryStatistic
            {
                CategoryName = c.Name,
                CourseCount = c.Courses.Count
            })
            .OrderByDescending(s => s.CourseCount)
            .ToListAsync();

        var topCourses = await _context.Courses
            .Select(c => new TopCourse
            {
                CourseName = c.Name,
                Lecturer = c.Lecturer,
                EnrollmentCount = c.Enrollments.Count
            })
            .OrderByDescending(c => c.EnrollmentCount)
            .Take(5)
            .ToListAsync();

        var recent = await _context.Enrollments
            .Include(e => e.Course)
            .Include(e => e.User)
            .OrderByDescending(e => e.EnrollDate)
            .Take(8)
            .Select(e => new RecentEnrollment
            {
                StudentName = e.User!.FullName ?? e.User.Email!,
                CourseName = e.Course!.Name,
                EnrollDate = e.EnrollDate
            })
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            TotalCourses = totalCourses,
            TotalStudents = totalStudents,
            TotalEnrollments = totalEnrollments,
            TotalCategories = totalCategories,
            TotalCredits = totalCredits,
            CategoryStatistics = categoryStats,
            TopCourses = topCourses,
            RecentEnrollments = recent
        };
        return View(vm);
    }
}
