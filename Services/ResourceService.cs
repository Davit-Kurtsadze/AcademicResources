using AcademicResources.Domain;
using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;
using AcademicResources.Domain.Exceptions;
using AcademicResources.Repositories;
using AcademicResources.Services.Storage;
using AcademicResources.Services.Workflow;

namespace AcademicResources.Services;

public record ResourceInput(string Title, string Description, ResourceType Type, AccessLevel AccessLevel, IFormFile? File);

public record FileDownload(Stream Content, string FileName);

public interface IResourceService
{
    IReadOnlyList<Resource> GetForUser(UserContext actor);
    IReadOnlyList<Resource> GetPendingReview(UserContext actor);
    Resource GetForView(int id, UserContext actor);
    IReadOnlyList<TransitionRule> GetAvailableTransitions(Resource resource, UserContext actor);
    bool CanEdit(Resource resource, UserContext actor);
    bool CanDelete(Resource resource, UserContext actor);
    Resource Create(ResourceInput input, UserContext actor);
    Resource Update(int id, ResourceInput input, UserContext actor);
    void Delete(int id, UserContext actor);
    Resource ChangeStatus(int id, ResourceStatus newStatus, string? comment, UserContext actor);
    FileDownload Download(int id, UserContext actor);
}


public class ResourceService : IResourceService
{
    private readonly IResourceRepository _resources;
    private readonly IResourceWorkflow _workflow;
    private readonly IAuditService _audit;
    private readonly IFileStorageService _storage;

    public ResourceService(IResourceRepository resources, IResourceWorkflow workflow,
        IAuditService audit, IFileStorageService storage)
    {
        _resources = resources;
        _workflow = workflow;
        _audit = audit;
        _storage = storage;
    }

    public IReadOnlyList<Resource> GetForUser(UserContext actor) => actor.Role switch
    {
        UserRole.Administrator => _resources.GetAll().OrderByDescending(r => r.UpdatedAt).ToList(),
        UserRole.Lecturer => _resources.GetByOwner(actor.Id),
        _ => _resources.GetApprovedForStudents()
    };

    public IReadOnlyList<Resource> GetPendingReview(UserContext actor)
    {
        if (!actor.IsAdmin) throw Denied(actor, null, "განხილვის სიის ნახვა");
        return _resources.GetByStatus(ResourceStatus.PendingReview);
    }

    public Resource GetForView(int id, UserContext actor)
    {
        var resource = GetOrThrow(id);
        EnsureCanView(resource, actor);
        _audit.Log(AuditAction.ResourceViewed, actor, id, $"ნახვა: „{resource.Title}“");
        return resource;
    }

    public IReadOnlyList<TransitionRule> GetAvailableTransitions(Resource resource, UserContext actor) =>
        _workflow.GetAvailableTransitions(resource, actor);

    public bool CanEdit(Resource r, UserContext actor) =>
        actor.IsLecturer && r.OwnerId == actor.Id &&
        r.Status is ResourceStatus.Draft or ResourceStatus.Returned;

    public bool CanDelete(Resource r, UserContext actor) =>
        actor.IsLecturer && r.OwnerId == actor.Id && r.Status == ResourceStatus.Draft;

    public Resource Create(ResourceInput input, UserContext actor)
    {
        if (!actor.IsLecturer) throw Denied(actor, null, "რესურსის ატვირთვა");

        var now = DateTime.Now;
        var resource = new Resource
        {
            Title = input.Title.Trim(),
            Description = input.Description.Trim(),
            Type = input.Type,
            AccessLevel = input.AccessLevel,
            Status = ResourceStatus.Draft, // ახალი რესურსი ყოველთვის Draft-ია
            OwnerId = actor.Id,
            OwnerName = actor.Name,
            CreatedAt = now,
            UpdatedAt = now
        };
        AttachFile(resource, input.File);

        _resources.Add(resource);
        _audit.Log(AuditAction.ResourceCreated, actor, resource.Id,
            $"შეიქმნა „{resource.Title}“ ({resource.Type.ToGeorgian()}), სტატუსი: {resource.Status}");
        return resource;
    }

    public Resource Update(int id, ResourceInput input, UserContext actor)
    {
        var resource = GetOrThrow(id);
        if (!CanEdit(resource, actor))
            throw Denied(actor, id, $"რედაქტირება სტატუსში „{resource.Status.ToGeorgian()}“");

        var changes = new List<string>();
        if (resource.Title != input.Title.Trim()) changes.Add($"სათაური: „{resource.Title}“ → „{input.Title.Trim()}“");
        if (resource.Type != input.Type) changes.Add($"ტიპი: {resource.Type.ToGeorgian()} → {input.Type.ToGeorgian()}");
        if (resource.AccessLevel != input.AccessLevel) changes.Add($"წვდომა: {resource.AccessLevel.ToGeorgian()} → {input.AccessLevel.ToGeorgian()}");
        if (resource.Description != input.Description.Trim()) changes.Add("აღწერა შეიცვალა");

        resource.Title = input.Title.Trim();
        resource.Description = input.Description.Trim();
        resource.Type = input.Type;
        resource.AccessLevel = input.AccessLevel;

        if (input.File is { Length: > 0 })
        {
            var oldFile = resource.StoredFileName;
            AttachFile(resource, input.File);
            _storage.Delete(oldFile);
            changes.Add($"ფაილი ჩანაცვლდა: {resource.OriginalFileName}");
        }

        resource.UpdatedAt = DateTime.Now;
        _resources.Update(resource);
        _audit.Log(AuditAction.ResourceUpdated, actor, id,
            changes.Count > 0 ? string.Join("; ", changes) : "ცვლილება არ ყოფილა");
        return resource;
    }

    public void Delete(int id, UserContext actor)
    {
        var resource = GetOrThrow(id);
        if (!CanDelete(resource, actor))
            throw Denied(actor, id, $"წაშლა სტატუსში „{resource.Status.ToGeorgian()}“");

        _storage.Delete(resource.StoredFileName);
        _resources.Delete(id);
        _audit.Log(AuditAction.ResourceDeleted, actor, id, $"წაიშალა „{resource.Title}“");
    }

    public Resource ChangeStatus(int id, ResourceStatus newStatus, string? comment, UserContext actor)
    {
        var resource = GetOrThrow(id);
        var oldStatus = resource.Status;

        try
        {
            _workflow.EnsureCanTransition(resource, newStatus, actor, comment); // ყველა წესი ერთ ადგილას
        }
        catch (Exception ex) when (ex is BusinessRuleException or ForbiddenException)
        {
            _audit.Log(AuditAction.TransitionRejected, actor, id,
                $"{oldStatus} → {newStatus} უარყოფილია: {ex.Message}");
            throw;
        }

        resource.Status = newStatus;
        resource.UpdatedAt = DateTime.Now;
        if (newStatus == ResourceStatus.Approved) resource.PublishedAt ??= DateTime.Now;
        if (newStatus is ResourceStatus.Returned or ResourceStatus.Approved)
            resource.ReviewComment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

        _resources.Update(resource);
        _audit.Log(AuditAction.StatusChanged, actor, id,
            $"{oldStatus} → {newStatus}" + (string.IsNullOrWhiteSpace(comment) ? "" : $". კომენტარი: {comment.Trim()}"));
        return resource;
    }

    public FileDownload Download(int id, UserContext actor)
    {
        var resource = GetOrThrow(id);
        EnsureCanView(resource, actor);
        if (!resource.HasFile) throw new NotFoundException("რესურსს ფაილი არ აქვს მიმაგრებული.");

        var stream = _storage.Open(resource.StoredFileName!);
        _audit.Log(AuditAction.FileDownloaded, actor, id, $"ჩამოტვირთვა: {resource.OriginalFileName}");
        return new FileDownload(stream, resource.OriginalFileName ?? "file");
    }

    // ---- დამხმარე მეთოდები ----

    private Resource GetOrThrow(int id) => _resources.GetById(id) ?? throw new NotFoundException();

    /// <summary>
    /// ხილვადობის წესები:
    /// ადმინი ხედავს ყველაფერს; ლექტორი თავის რესურსებს და სხვა ლექტორების დამტკიცებულებს;
    /// სტუდენტი მხოლოდ დამტკიცებულ და „სტუდენტებისთვის ხელმისაწვდომ“ რესურსს.
    /// </summary>
    private void EnsureCanView(Resource r, UserContext actor)
    {
        var allowed = actor.Role switch
        {
            UserRole.Administrator => true,
            UserRole.Lecturer => r.OwnerId == actor.Id || r.Status == ResourceStatus.Approved,
            _ => r.Status == ResourceStatus.Approved && r.AccessLevel == AccessLevel.AllStudents
        };
        if (!allowed) throw Denied(actor, r.Id, $"„{r.Title}“-ის ნახვა");
    }

    private void AttachFile(Resource resource, IFormFile? file)
    {
        if (file is not { Length: > 0 }) return;
        resource.StoredFileName = _storage.Save(file);
        resource.OriginalFileName = Path.GetFileName(file.FileName);
    }

    private ForbiddenException Denied(UserContext actor, int? resourceId, string what)
    {
        _audit.Log(AuditAction.AccessDenied, actor, resourceId, $"აკრძალული მოქმედება: {what}");
        return new ForbiddenException();
    }
}
