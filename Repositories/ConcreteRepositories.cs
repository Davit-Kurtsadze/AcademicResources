using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;

namespace AcademicResources.Repositories;

public class UserRepository : JsonFileRepository<User>, IUserRepository
{
    public UserRepository(string path) : base(path) { }

    public User? GetByEmail(string email) =>
        Find(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
}

public class ResourceRepository : JsonFileRepository<Resource>, IResourceRepository
{
    public ResourceRepository(string path) : base(path) { }

    public IReadOnlyList<Resource> GetByOwner(int ownerId) =>
        Find(r => r.OwnerId == ownerId).OrderByDescending(r => r.UpdatedAt).ToList();

    public IReadOnlyList<Resource> GetByStatus(ResourceStatus status) =>
        Find(r => r.Status == status).OrderBy(r => r.UpdatedAt).ToList();

    public IReadOnlyList<Resource> GetApprovedForStudents() =>
        Find(r => r.Status == ResourceStatus.Approved && r.AccessLevel == AccessLevel.AllStudents)
            .OrderByDescending(r => r.PublishedAt).ToList();
}

public class AuditLogRepository : JsonFileRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(string path) : base(path) { }

    public IReadOnlyList<AuditLog> Query(AuditAction? action, int? resourceId) =>
        Find(l => (action is null || l.Action == action) && (resourceId is null || l.ResourceId == resourceId))
            .OrderByDescending(l => l.Timestamp).ToList();
}
