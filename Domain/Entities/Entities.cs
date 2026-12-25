using AcademicResources.Domain.Enums;

namespace AcademicResources.Domain.Entities;

public abstract class EntityBase
{
    public int Id { get; set; }
}

public class User : EntityBase
{
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }
}

public class Resource : EntityBase
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public ResourceType Type { get; set; }
    public AccessLevel AccessLevel { get; set; }
    public ResourceStatus Status { get; set; } = ResourceStatus.Draft;

    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = "";

    public string? OriginalFileName { get; set; }
    public string? StoredFileName { get; set; }

    public string? ReviewComment { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public bool HasFile => !string.IsNullOrEmpty(StoredFileName);
}

public class AuditLog : EntityBase
{
    public DateTime Timestamp { get; set; }
    public int? UserId { get; set; }
    public string UserName { get; set; } = "";
    public AuditAction Action { get; set; }
    public int? ResourceId { get; set; }
    public string Details { get; set; } = "";
    public string IpAddress { get; set; } = "";
}
