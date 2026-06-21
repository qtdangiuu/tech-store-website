using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteBanHang.Extensions;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repositories;

namespace WebsiteBanHang.Controllers
{
    [Authorize]
    public class ShoppingCartController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShoppingCartController(
            IProductRepository productRepository,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _productRepository = productRepository;
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart")
                ?? new ShoppingCart();

            return View(cart);
        }

        public async Task<IActionResult> AddToCart(
        int productId,
        int quantity = 1)
        {
            var product = await _productRepository.GetByIdAsync(productId);


if (product == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart")
                ?? new ShoppingCart();

            cart.AddItem(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });

            HttpContext.Session.SetObjectAsJson("Cart", cart);

            var returnUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));

}


        [HttpPost]
        public IActionResult UpdateQuantity(
            int productId,
            int quantity)
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart");

            if (cart == null)
            {
                return Json(new
                {
                    success = false
                });
            }

            cart.UpdateQuantity(productId, quantity);

            HttpContext.Session
                .SetObjectAsJson("Cart", cart);

            var item = cart.Items
                .FirstOrDefault(x => x.ProductId == productId);

            decimal itemTotal = item != null
                ? item.Price * item.Quantity
                : 0;

            return Json(new
            {
                success = true,
                itemTotal,
                cartTotal = cart.TotalPrice,
                cartQuantity = cart.TotalQuantity
            });
        }

        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart");

            if (cart != null)
            {
                cart.RemoveItem(productId);

                HttpContext.Session
                    .SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = HttpContext.Session
            .GetObjectFromJson<ShoppingCart>("Cart");

            if (cart == null || !cart.Items.Any())
            {
                TempData["Error"] = "Giỏ hàng đang trống.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);

            var order = new Order();

            if (user != null)
            {
                order.CustomerName = user.FullName ?? "";
                order.PhoneNumber = user.PhoneNumber ?? "";
                order.ShippingAddress = user.Address ?? "";
            }

            return View(order);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart");

            if (cart == null || !cart.Items.Any())
            {
                TempData["Error"] = "Giỏ hàng đang trống.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(order);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Challenge();
            }

            order.UserId = user.Id;
            order.OrderDate = DateTime.Now;
            order.TotalPrice = cart.TotalPrice;

            order.OrderDetails = cart.Items
                .Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                })
                .ToList();

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction(
                nameof(OrderCompleted),
                new { id = order.Id });
        }

        [HttpGet]
        public IActionResult OrderCompleted(int id)
        {
            ViewBag.OrderId = id;

            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetCartCount()
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<ShoppingCart>("Cart")
                ?? new ShoppingCart();

            return Json(cart.TotalQuantity);
        }
    }
}