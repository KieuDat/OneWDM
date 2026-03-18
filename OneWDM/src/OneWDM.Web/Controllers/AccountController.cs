using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneWDM.Application.Interfaces;
using OneWDM.Domain.Interfaces;
using System.Security.Claims;

namespace OneWDM.Web.Controllers;

public class AccountController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;
    private readonly IPermissionService _permissionService;

    public AccountController(IUserRepository userRepository, IAuthService authService, IPermissionService permissionService)
    {
        _userRepository = userRepository;
        _authService = authService;
        _permissionService = permissionService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "CongNhat");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var user = await _userRepository.GetByUsernameAsync(username);

        bool valid = false;
        if (user != null && user.IsActive)
        {
            valid = _authService.VerifyPassword(password, user.PasswordHash);
            if (!valid && !string.IsNullOrEmpty(user.PasswordHash_SHA))
                valid = _authService.VerifyPasswordSHA(password, user.PasswordHash_SHA);
        }

        if (!valid)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
            return View();
        }

        var permCodes = await _permissionService.GetCodesForUserAsync(user!.Id);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Username),
            new("FullName", user.FullName),
            new("UserId", user.Id),
        };
        claims.AddRange(permCodes.Select(code => new Claim("permission", code)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "CongNhat");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();
}
