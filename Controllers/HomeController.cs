using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsCmsMvc.Models;
using NewsCmsMvc.Repositories;

namespace NewsCmsMvc.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly IArticleRepository _articleRepository;

    public HomeController(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public IActionResult Index()
    {
        return View("Landing", _articleRepository.GetAll());
    }

    public IActionResult Article(string title)
    {
        var article = _articleRepository.GetByTitle(title);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    public IActionResult Error()
    {
        return View();
    }
}
