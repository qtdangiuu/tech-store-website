namespace WebsiteBanHang.Models
{
    public class UserRole
    {
        public int Id { get; set; }
        public string UserId { get; set; } // Lấy từ bảng AspNetUsers của Identity
        public string RoleName { get; set; } // Ví dụ: "Admin", "User"
    }
}
