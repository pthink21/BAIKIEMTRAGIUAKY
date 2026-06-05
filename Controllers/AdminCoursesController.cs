using CourseRegistration.Data;
using CourseRegistration.Models;
using CourseRegistration.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
[Route("admin/courses")]
public class AdminCoursesController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminCoursesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(courses);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var vm = new CourseViewModel
        {
            Categories = await BuildCategorySelectAsync()
        };
        return View(vm);
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await BuildCategorySelectAsync(model.CategoryId);
            return View(model);
        }

        var course = new Course
        {
            Name = model.Name,
            Image = model.Image,
            Credits = model.Credits,
            Lecturer = model.Lecturer,
            CategoryId = model.CategoryId
        };

        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm học phần mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null) return NotFound();

        var vm = new CourseViewModel
        {
            Id = course.Id,
            Name = course.Name,
            Image = course.Image,
            Credits = course.Credits,
            Lecturer = course.Lecturer,
            CategoryId = course.CategoryId,
            Categories = await BuildCategorySelectAsync(course.CategoryId)
        };
        return View(vm);
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            model.Categories = await BuildCategorySelectAsync(model.CategoryId);
            return View(model);
        }

        var course = await _context.Courses.FindAsync(id);
        if (course is null) return NotFound();

        course.Name = model.Name;
        course.Image = model.Image;
        course.Credits = model.Credits;
        course.Lecturer = model.Lecturer;
        course.CategoryId = model.CategoryId;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật học phần.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound();
        return View(course);
    }

    [HttpPost("delete/{id:int}")]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null) return NotFound();

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa học phần.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> BuildCategorySelectAsync(int? selectedId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name,
            Selected = selectedId.HasValue && c.Id == selectedId.Value
        });
    }
}
