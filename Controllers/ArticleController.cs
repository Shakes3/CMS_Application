using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsCmsMvc.Models;
using NewsCmsMvc.Models.ViewModels;
using NewsCmsMvc.Repositories;
using System.Security.Claims;
namespace NewsCmsMvc.Controllers;

[Authorize(Roles = "Admin,Writer")]
public class ArticleController : Controller
{
    private readonly IArticleRepository _articleRepository;

    public ArticleController(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public IActionResult MyArticles()
    {
        if (User.IsInRole(UserRole.Admin.ToString()))
        {
            return View(_articleRepository.GetAll());
        }

        return View(_articleRepository.GetByUserName(GetCurrentUsername()));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Editor", new ArticleEditorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ArticleEditorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Editor", model);
        }

        _articleRepository.Add(new Article
        {
            Title = model.Title,
            Content = model.Content,
            AuthorName = GetCurrentUsername(),
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        TempData["Message"] = "Article saved successfully.";
        return RedirectToAction(nameof(MyArticles));
    }

    [HttpGet]
    public IActionResult Edit(string title)
    {
        var article = _articleRepository.GetByTitle(title);
        if (article is null)
        {
            return NotFound();
        }

        if (!CanEdit(article))
        {
            return Forbid();
        }

        return View("Editor", new ArticleEditorViewModel
        {
            OriginalTitle = article.Title,
            Title = article.Title,
            Content = article.Content
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ArticleEditorViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.OriginalTitle))
        {
            return BadRequest();
        }

        var article = _articleRepository.GetByTitle(model.OriginalTitle);
        if (article is null)
        {
            return NotFound();
        }

        if (!CanEdit(article))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View("Editor", model);
        }

        article.Title = model.Title;
        article.Content = model.Content;
        article.AuthorName = GetCurrentUsername();
        article.UpdatedAtUtc = DateTime.UtcNow;

        _articleRepository.Update(model.OriginalTitle, article);
        TempData["Message"] = "Article updated successfully.";
        return RedirectToAction(nameof(MyArticles));
    }

    private string GetCurrentUsername()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "writer";
    }

    private bool CanEdit(Article article)
    {
        return User.IsInRole(UserRole.Admin.ToString()) || article.AuthorName.Equals(GetCurrentUsername(), StringComparison.OrdinalIgnoreCase);
    }
}
