using AcademicResources.Domain.Enums;
using AcademicResources.Domain.Exceptions;
using AcademicResources.Infrastructure;
using AcademicResources.Models.ViewModels;
using AcademicResources.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AcademicResources.Controllers;

[Authorize]
public class ResourcesController : Controller
{
    private readonly IResourceService _service;
    private readonly IAuditService _audit;

    public ResourcesController(IResourceService service, IAuditService audit)
    {
        _service = service;
        _audit = audit;
    }

    public IActionResult Index(ResourceStatus? status, string? q)
    {
        var actor = User.ToUserContext();
        var items = _service.GetForUser(actor).AsEnumerable();
        if (status is not null) items = items.Where(r => r.Status == status);
        if (!string.IsNullOrWhiteSpace(q))
            items = items.Where(r => r.Title.Contains(q, StringComparison.OrdinalIgnoreCase));

        ViewBag.Status = status;
        ViewBag.Query = q;
        return View(items.ToList());
    }

    public IActionResult Details(int id)
    {
        var actor = User.ToUserContext();
        var resource = _service.GetForView(id, actor);
        return View(new ResourceDetailsViewModel
        {
            Resource = resource,
            Transitions = _service.GetAvailableTransitions(resource, actor),
            History = actor.IsStudent ? Array.Empty<Domain.Entities.AuditLog>() : _audit.GetResourceHistory(id),
            CanEdit = _service.CanEdit(resource, actor),
            CanDelete = _service.CanDelete(resource, actor)
        });
    }

    [Authorize(Roles = nameof(UserRole.Lecturer))]
    public IActionResult Create() => View("Form", new ResourceFormViewModel());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = nameof(UserRole.Lecturer))]
    public IActionResult Create(ResourceFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        try
        {
            var created = _service.Create(ToInput(model), User.ToUserContext());
            TempData["Success"] = "რესურსი შეიქმნა Draft სტატუსით.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Form", model);
        }
    }

    [Authorize(Roles = nameof(UserRole.Lecturer))]
    public IActionResult Edit(int id)
    {
        var actor = User.ToUserContext();
        var r = _service.GetForView(id, actor);
        if (!_service.CanEdit(r, actor)) return RedirectToAction("AccessDenied", "Account");
        return View("Form", new ResourceFormViewModel
        {
            Id = r.Id, Title = r.Title, Description = r.Description, Type = r.Type,
            AccessLevel = r.AccessLevel, CurrentFileName = r.OriginalFileName
        });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = nameof(UserRole.Lecturer))]
    public IActionResult Edit(int id, ResourceFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        try
        {
            _service.Update(id, ToInput(model), User.ToUserContext());
            TempData["Success"] = "ცვლილებები შენახულია.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Form", model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = nameof(UserRole.Lecturer))]
    public IActionResult Delete(int id)
    {
        _service.Delete(id, User.ToUserContext());
        TempData["Success"] = "რესურსი წაიშალა.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ChangeStatus(int id, ResourceStatus newStatus, string? comment)
    {
        var updated = _service.ChangeStatus(id, newStatus, comment, User.ToUserContext());
        TempData["Success"] = $"სტატუსი შეიცვალა: {updated.Status.ToGeorgian()}";
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Download(int id)
    {
        var file = _service.Download(id, User.ToUserContext());
        return File(file.Content, "application/octet-stream", file.FileName);
    }

    private static ResourceInput ToInput(ResourceFormViewModel m) =>
        new(m.Title, m.Description, m.Type, m.AccessLevel, m.File);
}
