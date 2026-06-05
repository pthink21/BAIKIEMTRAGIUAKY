using System.Security.Claims;
using CourseRegistration.Data;
using CourseRegistration.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Controllers;

[Authorize(Roles = DbSeeder.StudentRole)]
[Route("enroll")]
public class EnrollmentController : Controller
{
    private readonly ApplicationDbContext _context;

    public EnrollmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("course/{courseId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int courseId, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);
        if (!courseExists) return NotFound();

        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (!alreadyEnrolled)
        {
            await _context.Enrollments.AddAsync(new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrollDate = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đăng ký học phần thành công.";
        }

        return RedirectBack(returnUrl);
    }

    [HttpPost("course/{courseId:int}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unenroll(int courseId, string? returnUrl = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (enrollment is not null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hủy đăng ký học phần thành công.";
        }

        return RedirectBack(returnUrl);
    }

    [HttpGet("my-courses")]
    public async Task<IActionResult> MyCourses()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var enrollments = await _context.Enrollments
            .Include(e => e.Course)!
                .ThenInclude(c => c!.Category)
            .Where(e => e.UserId == userId)
            .AsNoTracking()
            .OrderByDescending(e => e.EnrollDate)
            .ToListAsync();

        return View(enrollments);
    }

    private IActionResult RedirectBack(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}
