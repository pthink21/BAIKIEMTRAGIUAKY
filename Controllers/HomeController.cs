using CourseRegistration.Data;
using CourseRegistration.Models;
using CourseRegistration.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Controllers;

public class HomeController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("/")]
    [HttpGet("/home")]
    [HttpGet("/home/index")]
    [HttpGet("/courses")]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        if (page < 1) page = 1;

        var query = _context.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
        if (totalPages == 0) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var courses = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var enrolledIds = new HashSet<int>();
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                enrolledIds = (await _context.Enrollments
                    .Where(e => e.UserId == userId)
                    .Select(e => e.CourseId)
                    .ToListAsync()).ToHashSet();
            }
        }

        var vm = new CourseListViewModel
        {
            Courses = courses,
            CurrentPage = page,
            TotalPages = totalPages,
            SearchTerm = search,
            EnrolledCourseIds = enrolledIds
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound();

        return View(course);
    }

    public IActionResult Error() => View();
}
