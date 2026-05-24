using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreMvc.Models;
using PhoneStoreMvc.Services;
using PhoneStoreMvc.ViewModels;

namespace PhoneStoreMvc.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Accounts")]
public class AdminAccountsController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AdminAccountsController(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? role)
    {
        var allUsers = (await _userRepository.GetAllAsync()).ToList();
        IEnumerable<User> users = allUsers;

        if (!string.IsNullOrWhiteSpace(q))
        {
            users = users.Where(user =>
                user.FullName.Contains(q, StringComparison.InvariantCultureIgnoreCase) ||
                user.Email.Contains(q, StringComparison.InvariantCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            users = users.Where(user => user.Role == role);
        }

        return View(new AdminAccountsViewModel
        {
            Users = users.OrderByDescending(user => user.CreatedAt).ToList(),
            Query = q,
            Role = role,
            TotalUsers = allUsers.Count,
            AdminCount = allUsers.Count(user => user.Role == "Admin"),
            CustomerCount = allUsers.Count(user => user.Role == "Customer")
        });
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user is null ? NotFound() : View(user);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new UserEditViewModel());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserEditViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Vui lòng nhập mật khẩu.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await _userRepository.GetByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Email này đã tồn tại.");
            return View(model);
        }

        await _userRepository.AddAsync(new User
        {
            FullName = model.FullName.Trim(),
            Email = model.Email,
            Role = model.Role,
            PasswordHash = _passwordHasher.Hash(model.Password!)
        });

        TempData["StatusMessage"] = "Đã tạo tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(new UserEditViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        });
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(model.Password) && model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError(nameof(model.ConfirmPassword), "Mật khẩu xác nhận không khớp.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.Email = model.Email;
        user.Role = model.Role;
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = _passwordHasher.Hash(model.Password);
        }

        await _userRepository.UpdateAsync(user);
        TempData["StatusMessage"] = "Đã cập nhật tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentUserId == id.ToString())
        {
            TempData["StatusMessage"] = "Không thể xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        await _userRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Đã xóa tài khoản.";
        return RedirectToAction(nameof(Index));
    }
}
