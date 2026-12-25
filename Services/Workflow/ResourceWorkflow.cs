using AcademicResources.Domain;
using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;
using AcademicResources.Domain.Exceptions;

namespace AcademicResources.Services.Workflow;

public sealed record TransitionRule(
    ResourceStatus From,
    ResourceStatus To,
    UserRole RequiredRole,
    bool OwnerOnly,
    bool CommentRequired,
    string Label,
    string CssClass);

public interface IResourceWorkflow
{
    IReadOnlyList<TransitionRule> GetAvailableTransitions(Resource resource, UserContext actor);
    void EnsureCanTransition(Resource resource, ResourceStatus to, UserContext actor, string? comment);
}


public class ResourceWorkflow : IResourceWorkflow
{
    private static readonly IReadOnlyList<TransitionRule> Rules = new List<TransitionRule>
    {
        new(ResourceStatus.Draft,         ResourceStatus.PendingReview, UserRole.Lecturer,      true,  false, "გაგზავნა დასამტკიცებლად", "btn-primary"),
        new(ResourceStatus.Returned,      ResourceStatus.PendingReview, UserRole.Lecturer,      true,  false, "ხელახლა გაგზავნა",        "btn-primary"),
        new(ResourceStatus.PendingReview, ResourceStatus.Draft,         UserRole.Lecturer,      true,  false, "გამოხმობა (Draft)",       "btn-outline-secondary"),
        new(ResourceStatus.PendingReview, ResourceStatus.Approved,      UserRole.Administrator, false, false, "დამტკიცება",              "btn-success"),
        new(ResourceStatus.PendingReview, ResourceStatus.Returned,      UserRole.Administrator, false, true,  "დაბრუნება",               "btn-warning"),
        new(ResourceStatus.Approved,      ResourceStatus.Archived,      UserRole.Administrator, false, false, "დაარქივება",              "btn-outline-dark"),
        new(ResourceStatus.Archived,      ResourceStatus.Approved,      UserRole.Administrator, false, false, "აღდგენა",                 "btn-outline-success"),
    };

    public IReadOnlyList<TransitionRule> GetAvailableTransitions(Resource resource, UserContext actor) =>
        Rules.Where(r => r.From == resource.Status && IsActorAllowed(r, resource, actor)).ToList();

    public void EnsureCanTransition(Resource resource, ResourceStatus to, UserContext actor, string? comment)
    {
        var rule = Rules.FirstOrDefault(r => r.From == resource.Status && r.To == to)
            ?? throw new BusinessRuleException(
                $"გადასვლა „{resource.Status.ToGeorgian()}“ → „{to.ToGeorgian()}“ დაშვებული არ არის.");

        if (!IsActorAllowed(rule, resource, actor))
            throw new ForbiddenException("ამ სტატუსის შეცვლის უფლება არ გაქვთ.");
    }

    private static bool IsActorAllowed(TransitionRule rule, Resource resource, UserContext actor) =>
        actor.Role == rule.RequiredRole && (!rule.OwnerOnly || resource.OwnerId == actor.Id);
}
