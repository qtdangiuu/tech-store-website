using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
    public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            int? month,
            int? year)
        {
            var now = DateTime.Now;

            month ??= now.Month;
            year ??= now.Year;

            ViewBag.SelectedMonth = month;
            ViewBag.SelectedYear = year;
            ViewBag.TotalProducts =
                await _context.Products.CountAsync();

            ViewBag.TotalOrders =
                await _context.Orders.CountAsync();


            ViewBag.TotalCustomers =
                await _context.Users.CountAsync();


            ViewBag.TotalRevenue =
                await _context.Orders
                    .Where(x => x.Status == OrderStatus.Completed)
                    .SumAsync(x => (decimal?)x.TotalPrice) ?? 0;


            ViewBag.PendingOrders =
                await _context.Orders.CountAsync(
                    x => x.Status == OrderStatus.Pending);

            ViewBag.ProcessingOrders =
                await _context.Orders.CountAsync(
                    x => x.Status == OrderStatus.Processing);

            ViewBag.ShippingOrders =
                await _context.Orders.CountAsync(
                    x => x.Status == OrderStatus.Shipping);

            ViewBag.CompletedOrders =
                await _context.Orders.CountAsync(
                    x => x.Status == OrderStatus.Completed);

            ViewBag.CancelledOrders =
                await _context.Orders.CountAsync(
                    x => x.Status == OrderStatus.Cancelled);


            ViewBag.TodayRevenue =
                await _context.Orders
                    .Where(x =>
                        x.Status == OrderStatus.Completed &&
                        x.OrderDate.Date == DateTime.Today)
                    .SumAsync(x => (decimal?)x.TotalPrice) ?? 0;


            ViewBag.TodayOrders =
                await _context.Orders
                    .CountAsync(x =>
                        x.OrderDate.Date == DateTime.Today);


            ViewBag.FilterRevenue =
                await _context.Orders
                    .Where(x =>
                        x.Status == OrderStatus.Completed &&
                        x.OrderDate.Month == month &&
                        x.OrderDate.Year == year)
                    .SumAsync(x => (decimal?)x.TotalPrice) ?? 0;

            ViewBag.FilterOrderCount =
                await _context.Orders
                    .CountAsync(x =>
                        x.Status == OrderStatus.Completed &&
                        x.OrderDate.Month == month &&
                        x.OrderDate.Year == year);


            ViewBag.TopProducts =
                await _context.OrderDetails
                    .Include(x => x.Product)
                    .GroupBy(x => x.Product!.Name)
                    .Select(g => new
                    {
                        ProductName = g.Key,
                        QuantitySold = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.QuantitySold)
                    .Take(5)
                    .ToListAsync();

            return View();
        }
    }
}
