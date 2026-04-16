using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NewsCmsMvc.Models;
using NewsCmsMvc.Models.ViewModels;
using NewsCmsMvc.Repositories;
using NewsCmsMvc.Services;

namespace NewsCmsMvc.Controllers;

public class AccountController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly JwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AccountController(
        IUserRepository userRepository,
        JwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        UserAccount? user;
        try
        {
            user = _userRepository.GetByUsername(model.Username);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Database connection failed while validating login details.");
            return View(model);
        }

        if (user is null || !string.Equals(model.Password, user.PasswordHash, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        if (user.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Your registration is pending admin approval.");
            return View(model);
        }

        if (user.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Your registration request was rejected. Please contact the administrator.");
            return View(model);
        }

        // if (!user.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
        // {
        //     ModelState.AddModelError(string.Empty, "Your account is not active.");
        //     return View(model);
        // }

        // _userRepository.UpdateLastLogin(user.Username, DateTime.UtcNow);

        var token = _jwtTokenService.CreateToken(user);
        Response.Cookies.Append("cms_access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes)
        });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return user.Role switch
        {
            UserRole.Admin => RedirectToAction("Index", "Admin"),
            _ => RedirectToAction("MyArticles", "Article")
        };
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            if (_userRepository.UsernameExists(model.Username))
            {
                ModelState.AddModelError(nameof(model.Username), "That username is already in use.");
                return View(model);
            }

            if (_userRepository.EmailExists(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "That email is already in use.");
                return View(model);
            }

            _userRepository.CreatePendingWriter(new UserAccount
            {
                FullName = model.FullName,
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password,
                PhoneNumber = model.PhoneNumber,
                Role = UserRole.Writer,
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            });
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "The registration request could not be submitted.");
            return View(model);
        }

        TempData["Message"] = "Registration request submitted. An admin must approve your account before you can log in.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpGet]
    public IActionResult Token()
    {
        ViewBag.Token = Request.Cookies["cms_access_token"] ?? string.Empty;
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("cms_access_token");
        TempData["Message"] = "You have been signed out.";
        return RedirectToAction(nameof(Login));
    }
}
