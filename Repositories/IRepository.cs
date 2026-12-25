using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;

namespace AcademicResources.Repositories;

public interface IRepository<T> where T : EntityBase
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    IReadOnlyList<T> Find(Func<T, bool> predicate);
    T Add(T entity);
    void Update(T entity);
    void Delete(int id);
}

public interface IUserRepository : IRepository<User>
{
    User? GetByEmail(string email);
}

public interface IResourceRepository : IRepository<Resource>
{
    IReadOnlyList<Resource> GetByOwner(int ownerId);
    IReadOnlyList<Resource> GetByStatus(ResourceStatus status);
    IReadOnlyList<Resource> GetApprovedForStudents();
}

public interface IAuditLogRepository : IRepository<AuditLog>
{
    IReadOnlyList<AuditLog> Query(AuditAction? action, int? resourceId);
}
