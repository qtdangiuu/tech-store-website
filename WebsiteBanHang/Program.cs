using Microsoft.AspNetCore.Identity; // Nhận diện IdentityUser và IdentityRole
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Cấu hình kết nối Database SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CẤU HÌNH IDENTITY CHUẨN (Đã xóa bỏ hoàn toàn dòng AddDefaultIdentity thừa gây lỗi)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages(); // Kích hoạt các trang Đăng ký/Đăng nhập Razor của Identity

// 3. Đăng ký các Repository phục vụ quản lý sản phẩm
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 4. Kích hoạt Middleware xác thực hệ thống (Bắt buộc nằm sau UseRouting và trước Map)
app.UseAuthentication(); // Kiểm tra trạng thái Đăng nhập
app.UseAuthorization();  // Kiểm tra Quyền truy cập (Admin/Khách)

app.MapStaticAssets();

// Định tuyến trang chủ mặc định dẫn thẳng vào danh sách sản phẩm
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages(); // Ánh xạ tuyến đường khớp cho các trang quản lý tài khoản Identity

app.Run();