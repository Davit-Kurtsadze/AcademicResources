using AcademicResources.Domain.Enums;

namespace AcademicResources;

public static class DisplayText
{
    public static string ToGeorgian(this ResourceStatus s) => s switch
    {
        ResourceStatus.Draft => "Draft (დრაფტი)",
        ResourceStatus.PendingReview => "განხილვაში",
        ResourceStatus.Approved => "დამტკიცებული",
        ResourceStatus.Returned => "დაბრუნებული",
        ResourceStatus.Archived => "დაარქივებული",
        _ => s.ToString()
    };

    public static string BadgeClass(this ResourceStatus s) => s switch
    {
        ResourceStatus.Draft => "bg-secondary",
        ResourceStatus.PendingReview => "bg-info text-dark",
        ResourceStatus.Approved => "bg-success",
        ResourceStatus.Returned => "bg-warning text-dark",
        ResourceStatus.Archived => "bg-dark",
        _ => "bg-light text-dark"
    };

    public static string ToGeorgian(this ResourceType t) => t switch
    {
        ResourceType.Lecture => "ლექცია",
        ResourceType.Syllabus => "სილაბუსი",
        ResourceType.Material => "მასალა",
        _ => t.ToString()
    };

    public static string ToGeorgian(this AccessLevel a) => a switch
    {
        AccessLevel.AllStudents => "სტუდენტებისთვის ხელმისაწვდომი",
        AccessLevel.StaffOnly => "მხოლოდ პერსონალისთვის",
        _ => a.ToString()
    };

    public static string ToGeorgian(this UserRole r) => r switch
    {
        UserRole.Student => "სტუდენტი",
        UserRole.Lecturer => "ლექტორი",
        UserRole.Administrator => "ადმინისტრატორი",
        _ => r.ToString()
    };

    public static string ToGeorgian(this AuditAction a) => a switch
    {
        AuditAction.LoginSuccess => "შესვლა",
        AuditAction.LoginFailed => "შესვლის წარუმატებელი მცდელობა",
        AuditAction.Logout => "გასვლა",
        AuditAction.ResourceCreated => "რესურსის შექმნა",
        AuditAction.ResourceUpdated => "რესურსის რედაქტირება",
        AuditAction.ResourceDeleted => "რესურსის წაშლა",
        AuditAction.StatusChanged => "სტატუსის ცვლილება",
        AuditAction.ResourceViewed => "რესურსის ნახვა",
        AuditAction.FileDownloaded => "ფაილის ჩამოტვირთვა",
        AuditAction.AccessDenied => "წვდომა აკრძალულია",
        AuditAction.TransitionRejected => "გადასვლა უარყოფილია",
        _ => a.ToString()
    };
}
