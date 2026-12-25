using System.Security.Cryptography;
using AcademicResources.Domain;
using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;
using AcademicResources.Repositories;

namespace AcademicResources.Services;

public interface IAuthService
{
    User? ValidateCredentials(string email, string password);
    void Seed();
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IAuditService _audit;

    public AuthService(IUserRepository users, IAuditService audit)
    {
        _users = users;
        _audit = audit;
    }

    public User? ValidateCredentials(string email, string password)
    {
        var user = _users.GetByEmail(email.Trim());
        if (user is null || !Verify(password, user.PasswordHash))
        {
            _audit.Log(AuditAction.LoginFailed, null, null, $"წარუმატებელი შესვლა: {email}", email);
            return null;
        }

        var ctx = new UserContext(user.Id, user.FullName, user.Role);
        _audit.Log(AuditAction.LoginSuccess, ctx, null, $"შესვლა როლით: {user.Role.ToGeorgian()}");
        return user;
    }

    /// <summary>დემო მომხმარებლები (მხოლოდ თუ სისტემა ცარიელია).</summary>
    public void Seed()
    {
        if (_users.GetAll().Count > 0) return;
        _users.Add(new User { Email = "admin@uni.ge", FullName = "ნინო ადმინისტრატორი", Role = UserRole.Administrator, PasswordHash = Hash("Admin123!") });
        _users.Add(new User { Email = "lecturer@uni.ge", FullName = "გიორგი ლექტორი", Role = UserRole.Lecturer, PasswordHash = Hash("Lecturer123!") });
        _users.Add(new User { Email = "lecturer2@uni.ge", FullName = "მარიამ ლექტორი", Role = UserRole.Lecturer, PasswordHash = Hash("Lecturer123!") });
        _users.Add(new User { Email = "student@uni.ge", FullName = "ლუკა სტუდენტი", Role = UserRole.Student, PasswordHash = Hash("Student123!") });
    }

    private const int Iterations = 100_000;

    private static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool Verify(string password, string stored)
    {
        var parts = stored.Split('.');
        if (parts.Length != 3) return false;
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, int.Parse(parts[0]), HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
