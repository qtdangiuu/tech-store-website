using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // 1. BẮT BUỘC: Thêm thư viện Identity
using Microsoft.EntityFrameworkCore;

namespace WebsiteBanHang.Models
{
    // 2. BẮT BUỘC: Đổi từ DbContext thành IdentityDbContext
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 3. BẮT BUỘC: Giữ nguyên dòng base này đầu tiên để Identity khởi tạo các cấu hình bảng của nó
            base.OnModelCreating(modelBuilder);

            // Cấu hình mối quan hệ 1-N giữa Category và Product
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình mối quan hệ 1-N giữa Product và ProductImage
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Giữ nguyên phần chèn sẵn dữ liệu danh mục của bạn
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "💻 Máy tính & Laptop" },
                new Category { Id = 2, Name = "📱 Điện thoại & Tablet" },
                new Category { Id = 3, Name = "🎧 Phụ kiện công nghệ" }
            );
        }
    }
}