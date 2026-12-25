namespace AcademicResources.Domain.Enums;

/// <summary>მომხმარებლის როლი (წვდომის დონე სისტემაში).</summary>
public enum UserRole
{
    Student = 0,
    Lecturer = 1,
    Administrator = 2
}

/// <summary>რესურსის ტიპი.</summary>
public enum ResourceType
{
    Lecture = 0,
    Syllabus = 1,
    Material = 2
}

/// <summary>რესურსის ციკლის სტატუსი. ცვლილება ხდება მხოლოდ ResourceWorkflow-ის წესებით.</summary>
public enum ResourceStatus
{
    Draft = 0,
    PendingReview = 1,
    Approved = 2,
    Returned = 3,
    Archived = 4
}

/// <summary>ვის შეუძლია დამტკიცებული რესურსის ნახვა.</summary>
public enum AccessLevel
{
    /// <summary>სტუდენტები, ლექტორები და ადმინისტრატორები.</summary>
    AllStudents = 0,
    /// <summary>მხოლოდ ლექტორები და ადმინისტრატორები (შიდა მასალა).</summary>
    StaffOnly = 1
}

/// <summary>ლოგირებადი მოქმედებები.</summary>
public enum AuditAction
{
    LoginSuccess = 0,
    LoginFailed = 1,
    Logout = 2,
    ResourceCreated = 3,
    ResourceUpdated = 4,
    ResourceDeleted = 5,
    StatusChanged = 6,
    ResourceViewed = 7,
    FileDownloaded = 8,
    AccessDenied = 9,
    TransitionRejected = 10
}
