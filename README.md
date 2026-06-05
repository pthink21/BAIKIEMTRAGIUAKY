# Course Registration — Hệ thống đăng ký học phần

Ứng dụng web ASP.NET Core MVC cho phép sinh viên đăng ký học phần và admin quản lý.

## Công nghệ

- ASP.NET Core 8.0 MVC
- Entity Framework Core 8 + SQL Server (LocalDB)
- ASP.NET Core Identity (Admin / Student roles)
- Bootstrap 5 + Bootstrap Icons
- Google OAuth (External Login)

## Tính năng

- Trang chủ hiển thị danh sách học phần (24 học phần mẫu, 7 danh mục), phân trang 5/trang, tìm kiếm theo tên
- CRUD học phần cho Admin
- Đăng ký / hủy đăng ký học phần (chỉ Student)
- Trang "Học phần của tôi"
- Đăng nhập bằng Google (External Login)
- Dashboard admin: 4 KPI + thống kê theo danh mục + top học phần + đăng ký gần đây
- Phân quyền: `/admin/**` cho Admin, `/enroll/**` cho Student, `/courses` cho mọi người
- Giao diện tiếng Việt, gradient hiện đại

## Cài đặt

### Yêu cầu
- .NET 8.0 SDK
- SQL Server LocalDB (cài kèm Visual Studio) hoặc SQL Server bất kỳ

### Các bước

1. Clone repo và copy file cấu hình:
   ```bash
   git clone https://github.com/pthink21/BAIKIEMTRAGIUAKY.git
   cd BAIKIEMTRAGIUAKY
   cp appsettings.example.json appsettings.json
   ```

2. Sửa `appsettings.json`:
   - Cập nhật `ConnectionStrings:DefaultConnection` cho SQL Server của bạn
   - (Tùy chọn) Điền `Authentication:Google:ClientId` / `ClientSecret` để bật đăng nhập Google

3. Trust dev HTTPS cert:
   ```bash
   dotnet dev-certs https --trust
   ```

4. Chạy:
   ```bash
   dotnet run
   ```

5. Mở `https://localhost:5000`

## Tài khoản mặc định

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Admin | `admin@course.local` | `Admin@123` |
| Sinh viên | `sv01@course.local` → `sv03@course.local` | `Student@123` |

Database tự tạo qua EF Core migration khi chạy lần đầu.

## Cấu hình Google OAuth (tùy chọn)

1. https://console.cloud.google.com → tạo project
2. APIs & Services → OAuth consent screen → External → điền tên app
3. Credentials → Create OAuth client ID → Web application
4. Authorized redirect URIs:
   - `https://localhost:5000/signin-google`
5. Copy Client ID + Client Secret vào `appsettings.json`

## Cấu trúc

```
Controllers/    Account, Home, AdminCourses, Admin (Dashboard), Enrollment
Models/         ApplicationUser, Category, Course, Enrollment
ViewModels/     LoginVM, RegisterVM, CourseVM, CourseListVM, DashboardVM
Data/           ApplicationDbContext, DbSeeder
Views/          Razor views (tiếng Việt)
Migrations/     EF Core migrations
```
