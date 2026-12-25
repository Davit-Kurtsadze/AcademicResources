using AcademicResources.Domain;
using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;
using AcademicResources.Repositories;

namespace AcademicResources.Services;

public interface IAuditService
{
    void Log(AuditAction action, UserContext? actor, int? resourceId, string details, string? userNameOverride = null);
    IReadOnlyList<AuditLog> Query(AuditAction? action, int? resourceId);
    IReadOnlyList<AuditLog> GetResourceHistory(int resourceId);
}

/// <summary>ცენტრალიზებული ლოგირება: ყველა მნიშვნელოვანი მოქმედება აქ ინახება.</summary>
public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _logs;
    private readonly IHttpContextAccessor _http;

    public AuditService(IAuditLogRepository logs, IHttpContextAccessor http)
    {
        _logs = logs;
        _http = http;
    }

    public void Log(AuditAction action, UserContext? actor, int? resourceId, string details, string? userNameOverride = null)
    {
        _logs.Add(new AuditLog
        {
            Timestamp = DateTime.Now,
            UserId = actor?.Id,
            UserName = actor?.Name ?? userNameOverride ?? "უცნობი",
            Action = action,
            ResourceId = resourceId,
            Details = details,
            IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "-"
        });
    }

    public IReadOnlyList<AuditLog> Query(AuditAction? action, int? resourceId) => _logs.Query(action, resourceId);

    public IReadOnlyList<AuditLog> GetResourceHistory(int resourceId) =>
        _logs.Query(null, resourceId).Where(l => l.Action != AuditAction.ResourceViewed).ToList();
}
