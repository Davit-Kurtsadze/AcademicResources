using AcademicResources.Domain.Enums;
using AcademicResources.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicResources.Controllers;

[Authorize(Roles = nameof(UserRole.Administrator))]
public class LogsController : Controller
{
    private readonly IAuditService _audit;

    public LogsController(IAuditService audit) => _audit = audit;

    public IActionResult Index(AuditAction? action, int? resourceId)
    {
        ViewBag.Action = action;
        ViewBag.ResourceId = resourceId;
        return View(_audit.Query(action, resourceId).Take(500).ToList());
    }
}
