using AcademicResources.Domain.Enums;
using AcademicResources.Infrastructure;
using AcademicResources.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicResources.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IResourceService _resources;

    public HomeController(IResourceService resources) => _resources = resources;

    public IActionResult Index()
    {
        var actor = User.ToUserContext();
        var list = _resources.GetForUser(actor);
        ViewBag.Counts = list.GroupBy(r => r.Status).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.Total = list.Count;
        return View();
    }
}
