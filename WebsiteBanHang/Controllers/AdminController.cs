using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        // 1. Kiểm tra quyền Admin bằng chuẩn Identity
        if (!User.IsInRole("Admin")) return Forbid();

        var users = _userManager.Users.ToList();
        var adminIds = new List<string>();

        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                adminIds.Add(user.Id);
        }
        ViewBag.AdminIds = adminIds;
        return View(users);
    }

    [HttpPost]
    public async Task<IActionResult> GrantRole(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            // Ghi vào bảng AspNetUserRoles chuẩn
            await _userManager.AddToRoleAsync(user, "Admin");
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveRole(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            // Xóa khỏi bảng AspNetUserRoles chuẩn
            await _userManager.RemoveFromRoleAsync(user, "Admin");
        }
        return RedirectToAction("Index");
    }
}