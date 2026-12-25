using AcademicResources.Domain.Enums;
using AcademicResources.Infrastructure;
using AcademicResources.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicResources.Controllers;

[Authorize(Roles = nameof(UserRole.Administrator))]
public class ReviewController : Controller
{
    private readonly IResourceService _service;

    public ReviewController(IResourceService service) => _service = service;

    public IActionResult Index() => View(_service.GetPendingReview(User.ToUserContext()));
}
