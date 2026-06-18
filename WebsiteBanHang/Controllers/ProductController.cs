using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repositories;

namespace WebsiteBanHang.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // 1. HIỂN THỊ DANH SÁCH SẢN PHẨM (Tích hợp tìm kiếm & lọc danh mục 4x1)
        public async Task<IActionResult> Index(
    string searchString,
    int? categoryId,
    string sortOrder,
    int page = 1)
        {
            const int pageSize = 12;

            var products = await _productRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                    || (p.Description != null &&
                        p.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            switch (sortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "name":
                    products = products.OrderBy(p => p.Name);
                    break;
            }

            int totalProducts = products.Count();

            products = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages =
                (int)Math.Ceiling((double)totalProducts / pageSize);

            ViewBag.TotalProducts = totalProducts;

            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortOrder = sortOrder;

            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories =
                new SelectList(categories, "Id", "Name", categoryId);

            return View(products.ToList());
        }

        // 2. HIỂN THỊ FORM THÊM SẢN PHẨM MỚI
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // 3. XỬ LÝ THÊM SẢN PHẨM MỚI
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageProduct)
        {
            // Loại bỏ kiểm tra ModelState cho file ảnh tải lên riêng biệt và chuỗi ImageUrl gốc
            ModelState.Remove("imageProduct");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                if (imageProduct != null)
                {
                    product.ImageUrl = await SaveImage(imageProduct);
                }
                else
                {
                    product.ImageUrl = "/images/no-image.png"; // Gán ảnh tạm thời nếu không up ảnh
                }

                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 4. HIỂN THỊ FORM CẬP NHẬT SẢN PHẨM
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 5. XỬ LÝ CẬP NHẬT SẢN PHẨM (Đã sửa lỗi mất ảnh cũ)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile imageProduct)
        {
            ModelState.Remove("imageProduct");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                // Lấy sản phẩm gốc hiện tại trong Database ra để đối chiếu dữ liệu ảnh
                var existingProduct = await _productRepository.GetByIdAsync(product.Id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                if (imageProduct != null)
                {
                    // Nếu người dùng chọn ảnh mới -> Lưu file mới và gán đường dẫn mới
                    product.ImageUrl = await SaveImage(imageProduct);
                }
                else
                {
                    // Nếu không chọn ảnh mới -> Giữ nguyên đường dẫn ảnh cũ của sản phẩm đó trong DB
                    product.ImageUrl = existingProduct.ImageUrl;
                }

                // Ánh xạ các thông tin mới đè lên thực thể cũ được theo dõi bởi EF Core
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.ImageUrl = product.ImageUrl;

                await _productRepository.UpdateAsync(existingProduct);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 6. HIỂN THỊ THÔNG TIN CHI TIẾT SẢN PHẨM
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // 7. HIỂN THỊ FORM XÁC NHẬN XÓA SẢN PHẨM
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // 8. XỬ LÝ XÓA SẢN PHẨM QUA AJAX (ĐÃ THAY ĐỔI ĐỂ TRẢ VỀ JSON)
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Thực hiện gọi Repository để xóa dữ liệu ngầm trong SQL Server
                await _productRepository.DeleteAsync(id);

                // Trả về định dạng JSON báo thành công để JavaScript nhận diện và xóa hiệu ứng
                return Json(new { success = true, message = "Xóa sản phẩm thành công!" });
            }
            catch (Exception ex)
            {
                // Trả về trạng thái thất bại nếu có ràng buộc dữ liệu hoặc lỗi hệ thống
                return Json(new { success = false, message = "Không thể xóa sản phẩm này. Lỗi: " + ex.Message });
            }
        }

        // ==================== HÀM BỔ TRỢ: LƯU ẢNH AN TOÀN VÀO WWWROOT ====================
        private async Task<string> SaveImage(IFormFile image)
        {
            // Sử dụng Path.Combine với Directory.GetCurrentDirectory() giúp định vị thư mục chuẩn xác hơn
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Tạo tên file độc nhất bằng Guid để tránh trùng tên file làm ghi đè ảnh của sản phẩm khác
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
            var savePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return "/images/" + uniqueFileName;
        }
    }
}