namespace WebsiteBanHang.Models
{
    public enum OrderStatus
    {
        Pending,      // Chờ xác nhận
        Processing,   // Đang xử lý
        Shipping,     // Đang giao
        Completed,    // Hoàn thành
        Cancelled     // Đã hủy
    }
}
