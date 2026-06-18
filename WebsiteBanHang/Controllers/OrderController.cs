using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;

[Authorize]
public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrderController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> History()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Challenge();

        var orders = await _context.Orders
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Challenge();

        var order = await _context.Orders
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.UserId == user.Id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manage(
     OrderStatus? status,
     string? phoneNumber)
    {
        var orders = _context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(d => d.Product)
            .OrderByDescending(o => o.OrderDate)
            .AsQueryable();

        if (status.HasValue)
        {
            orders = orders.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrEmpty(phoneNumber))
        {
            orders = orders.Where(x =>
                x.PhoneNumber.Contains(phoneNumber));
        }

        ViewBag.SelectedStatus = status;
        ViewBag.PhoneNumber = phoneNumber;

        return View(await orders.ToListAsync());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return NotFound();

        order.Status = status;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Cập nhật trạng thái thành công!";

        return RedirectToAction(nameof(Manage));
    }

    [Authorize(Roles = "Admin")]
public async Task<IActionResult> AdminDetails(int id)
{
    var order = await _context.Orders
        .Include(x => x.OrderDetails)
        .ThenInclude(x => x.Product)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (order == null)
        return NotFound();

    return View(order);
}

}