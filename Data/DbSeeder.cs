using CourseRegistration.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string StudentRole = "Student";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await EnsureRolesAsync(roleManager);
        await EnsureAdminAsync(userManager);
        await EnsureSampleDataAsync(context);
        await EnsureSampleStudentsAsync(userManager, context);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AdminRole, StudentRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task EnsureAdminAsync(UserManager<ApplicationUser> userManager)
    {
        const string adminEmail = "admin@course.local";
        const string adminPassword = "Admin@123";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Quản trị hệ thống"
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, AdminRole);
            }
        }
    }

    private static async Task EnsureSampleDataAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Lập trình" },
            new Category { Name = "Cơ sở dữ liệu" },
            new Category { Name = "Mạng máy tính" },
            new Category { Name = "Công nghệ phần mềm" },
            new Category { Name = "Trí tuệ nhân tạo" },
            new Category { Name = "An toàn thông tin" },
            new Category { Name = "Kỹ năng mềm" }
        };
        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        const string img = "https://images.unsplash.com/photo-";
        var courses = new[]
        {
            new Course { Name = "Lập trình ASP.NET Core MVC", Credits = 3, Lecturer = "TS. Nguyễn Văn An", Image = $"{img}1517694712202-14dd9538aa97?w=600", CategoryId = categories[0].Id },
            new Course { Name = "Lập trình C# căn bản", Credits = 3, Lecturer = "TS. Trần Thị Bình", Image = $"{img}1633356122544-f134324a6cee?w=600", CategoryId = categories[0].Id },
            new Course { Name = "Lập trình Java hướng đối tượng", Credits = 4, Lecturer = "ThS. Phạm Quốc Hùng", Image = $"{img}1517077304055-6e89abbf09b0?w=600", CategoryId = categories[0].Id },
            new Course { Name = "Lập trình Python ứng dụng", Credits = 3, Lecturer = "ThS. Đỗ Minh Khoa", Image = $"{img}1526379095098-d400fd0bf935?w=600", CategoryId = categories[0].Id },
            new Course { Name = "Phát triển ứng dụng Web với React", Credits = 3, Lecturer = "ThS. Lê Hoàng Long", Image = $"{img}1633356122102-3fe601e05bd2?w=600", CategoryId = categories[0].Id },

            new Course { Name = "Quản trị SQL Server", Credits = 4, Lecturer = "ThS. Lê Văn Cường", Image = $"{img}1544383835-bda2bc66a55d?w=600", CategoryId = categories[1].Id },
            new Course { Name = "Entity Framework Core", Credits = 3, Lecturer = "ThS. Phạm Thị Dung", Image = $"{img}1555066931-4365d14bab8c?w=600", CategoryId = categories[1].Id },
            new Course { Name = "Cơ sở dữ liệu phân tán", Credits = 3, Lecturer = "TS. Nguyễn Thanh Tâm", Image = $"{img}1551288049-bebda4e38f71?w=600", CategoryId = categories[1].Id },
            new Course { Name = "NoSQL với MongoDB", Credits = 3, Lecturer = "ThS. Trần Văn Hải", Image = $"{img}1518770660439-4636190af475?w=600", CategoryId = categories[1].Id },

            new Course { Name = "Mạng máy tính căn bản", Credits = 3, Lecturer = "ThS. Hoàng Văn Em", Image = $"{img}1606857521015-7f9fcf423740?w=600", CategoryId = categories[2].Id },
            new Course { Name = "Quản trị mạng Cisco", Credits = 4, Lecturer = "TS. Bùi Quang Vinh", Image = $"{img}1558494949-ef010cbdcc31?w=600", CategoryId = categories[2].Id },
            new Course { Name = "Điện toán đám mây", Credits = 3, Lecturer = "ThS. Nguyễn Hoàng Sơn", Image = $"{img}1451187580459-43490279c0fa?w=600", CategoryId = categories[2].Id },

            new Course { Name = "Mẫu thiết kế phần mềm", Credits = 3, Lecturer = "TS. Võ Thị Phương", Image = $"{img}1542831371-29b0f74f9713?w=600", CategoryId = categories[3].Id },
            new Course { Name = "Kiến trúc phần mềm sạch", Credits = 4, Lecturer = "TS. Nguyễn Văn Giang", Image = $"{img}1461749280684-dccba630e2f6?w=600", CategoryId = categories[3].Id },
            new Course { Name = "Phát triển REST API", Credits = 3, Lecturer = "ThS. Trần Thị Hương", Image = $"{img}1581091226825-a6a2a5aee158?w=600", CategoryId = categories[3].Id },
            new Course { Name = "Kiểm thử phần mềm", Credits = 3, Lecturer = "ThS. Đặng Quốc Bảo", Image = $"{img}1516321318423-f06f85e504b3?w=600", CategoryId = categories[3].Id },

            new Course { Name = "Học máy căn bản", Credits = 4, Lecturer = "TS. Phan Anh Khoa", Image = $"{img}1485827404703-89b55fcc595e?w=600", CategoryId = categories[4].Id },
            new Course { Name = "Học sâu với TensorFlow", Credits = 4, Lecturer = "TS. Nguyễn Quốc Trung", Image = $"{img}1620712943543-bcc4688e7485?w=600", CategoryId = categories[4].Id },
            new Course { Name = "Xử lý ngôn ngữ tự nhiên", Credits = 3, Lecturer = "ThS. Lê Thị Mỹ", Image = $"{img}1535378620166-273708d44e4c?w=600", CategoryId = categories[4].Id },

            new Course { Name = "An toàn thông tin căn bản", Credits = 3, Lecturer = "ThS. Phạm Văn Đức", Image = $"{img}1550751827-4bd374c3f58b?w=600", CategoryId = categories[5].Id },
            new Course { Name = "Bảo mật ứng dụng web", Credits = 3, Lecturer = "TS. Trần Quang Minh", Image = $"{img}1563013544-824ae1b704d3?w=600", CategoryId = categories[5].Id },

            new Course { Name = "Kỹ năng giao tiếp chuyên nghiệp", Credits = 2, Lecturer = "ThS. Nguyễn Thu Trang", Image = $"{img}1521737604893-d14cc237f11d?w=600", CategoryId = categories[6].Id },
            new Course { Name = "Quản lý dự án phần mềm", Credits = 3, Lecturer = "TS. Hoàng Minh Tuấn", Image = $"{img}1454165804606-c3d57bc86b40?w=600", CategoryId = categories[6].Id }
        };

        await context.Courses.AddRangeAsync(courses);
        await context.SaveChangesAsync();
    }

    private static async Task EnsureSampleStudentsAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        if (await context.Enrollments.AnyAsync()) return;

        var sampleStudents = new[]
        {
            ("sv01@course.local", "Nguyễn Hoàng Anh"),
            ("sv02@course.local", "Trần Thanh Bình"),
            ("sv03@course.local", "Lê Quốc Cường")
        };

        foreach (var (email, fullName) in sampleStudents)
        {
            if (await userManager.FindByEmailAsync(email) is null)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };
                var result = await userManager.CreateAsync(user, "Student@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, StudentRole);
                }
            }
        }

        var students = await userManager.GetUsersInRoleAsync(StudentRole);
        var courses = await context.Courses.OrderBy(c => c.Id).Take(10).ToListAsync();
        var rng = new Random(42);

        foreach (var student in students)
        {
            var pickCount = rng.Next(2, 5);
            var picked = courses.OrderBy(_ => rng.Next()).Take(pickCount);
            foreach (var course in picked)
            {
                if (!await context.Enrollments.AnyAsync(e => e.UserId == student.Id && e.CourseId == course.Id))
                {
                    context.Enrollments.Add(new Enrollment
                    {
                        UserId = student.Id,
                        CourseId = course.Id,
                        EnrollDate = DateTime.UtcNow.AddDays(-rng.Next(1, 30))
                    });
                }
            }
        }
        await context.SaveChangesAsync();
    }
}
