using AcademicResources.Domain.Enums;

namespace AcademicResources.Domain;

public sealed record UserContext(int Id, string Name, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.Administrator;
    public bool IsLecturer => Role == UserRole.Lecturer;
    public bool IsStudent => Role == UserRole.Student;
}
