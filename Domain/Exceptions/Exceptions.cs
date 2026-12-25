namespace AcademicResources.Domain.Exceptions;

public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message = "რესურსი ვერ მოიძებნა.") : base(message) { }
}

/// <summary>მომხმარებელს არ აქვს მოქმედების შესრულების უფლება.</summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "ამ მოქმედების შესრულების უფლება არ გაქვთ.") : base(message) { }
}
