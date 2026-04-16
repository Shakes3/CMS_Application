using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsCmsMvc.Models;
using NewsCmsMvc.Models.ViewModels;
using NewsCmsMvc.Repositories;

namespace NewsCmsMvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IArticleRepository _articleRepository;

    public AdminController(IUserRepository userRepository, IArticleRepository articleRepository)
    {
        _userRepository = userRepository;
        _articleRepository = articleRepository;
    }

    public IActionResult Index()
    {
        var model = new AdminDashboardViewModel
        {
            Users = _userRepository.GetAll(),
            PendingRegistrationRequests = _userRepository.GetPendingApprovals(),
            RecentArticles = _articleRepository.GetAll()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateRole(string username, UserRole role)
    {
        _userRepository.UpdateRole(username, role);
        TempData["Message"] = "User role updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ApproveUser(string username)
    {
        _userRepository.UpdateStatus(username, "Approved");
        TempData["Message"] = "User approved successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RejectUser(string username)
    {
        _userRepository.UpdateStatus(username, "Rejected");
        TempData["Message"] = "User request rejected.";
        return RedirectToAction(nameof(Index));
    }
}
