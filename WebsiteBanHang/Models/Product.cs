using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace WebsiteBanHang.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("Mã sản phẩm")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        [DisplayName("Tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        // Đã sửa lại khoảng giá rộng hơn để phù hợp với giá tiền VNĐ của đồ công nghệ
        [Range(1000, (double)decimal.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 1,000 VNĐ")]
        [DisplayName("Giá bán")]
        public decimal Price { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; } // Thêm dấu ? để cho phép null nếu không nhập mô tả

        [DisplayName("Hình ảnh")]
        public string? ImageUrl { get; set; }

        // Phục vụ cho tính năng Album nhiều ảnh sản phẩm (Rất tốt!)
        public List<ProductImage>? Images { get; set; }

        [ForeignKey("Category")]
        [DisplayName("Mã danh mục")]
        public int CategoryId { get; set; }

        [DisplayName("Danh mục")]
        public Category? Category { get; set; }
        public List<OrderDetail>? OrderDetails { get; set; }
    }
}