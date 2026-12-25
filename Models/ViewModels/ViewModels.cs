using System.ComponentModel.DataAnnotations;
using AcademicResources.Domain.Entities;
using AcademicResources.Domain.Enums;
using AcademicResources.Services.Workflow;

namespace AcademicResources.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "ელ-ფოსტა სავალდებულოა")]
    [EmailAddress(ErrorMessage = "ელ-ფოსტის ფორმატი არასწორია")]
    [Display(Name = "ელ-ფოსტა")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "პაროლი სავალდებულოა")]
    [DataType(DataType.Password)]
    [Display(Name = "პაროლი")]
    public string Password { get; set; } = "";
}

public class ResourceFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "სათაური სავალდებულოა")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "სათაური უნდა იყოს 3–150 სიმბოლო")]
    [Display(Name = "სათაური")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "აღწერა სავალდებულოა")]
    [StringLength(2000, ErrorMessage = "აღწერა მაქსიმუმ 2000 სიმბოლოა")]
    [Display(Name = "აღწერა")]
    public string Description { get; set; } = "";

    [Display(Name = "ტიპი")]
    public ResourceType Type { get; set; }

    [Display(Name = "წვდომის დონე (დამტკიცების შემდეგ)")]
    public AccessLevel AccessLevel { get; set; }

    [Display(Name = "ფაილი (pdf, docx, pptx... მაქს. 10 მბ)")]
    public IFormFile? File { get; set; }

    public string? CurrentFileName { get; set; }
}

public class ResourceDetailsViewModel
{
    public required Resource Resource { get; init; }
    public required IReadOnlyList<TransitionRule> Transitions { get; init; }
    public required IReadOnlyList<AuditLog> History { get; init; }
    public bool CanEdit { get; init; }
    public bool CanDelete { get; init; }
}
