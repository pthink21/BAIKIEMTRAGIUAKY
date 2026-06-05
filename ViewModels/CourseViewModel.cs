using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseRegistration.ViewModels;

public class CourseViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên học phần")]
    [StringLength(200)]
    [Display(Name = "Tên học phần")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Đường dẫn ảnh")]
    public string? Image { get; set; }

    [Range(1, 20, ErrorMessage = "Số tín chỉ phải từ {1} đến {2}")]
    [Display(Name = "Số tín chỉ")]
    public int Credits { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên giảng viên")]
    [StringLength(150)]
    [Display(Name = "Giảng viên")]
    public string Lecturer { get; set; } = string.Empty;

    [Display(Name = "Danh mục")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục")]
    public int CategoryId { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}
