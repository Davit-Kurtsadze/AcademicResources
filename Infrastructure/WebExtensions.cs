using System.Security.Claims;
using AcademicResources.Domain;
using AcademicResources.Domain.Enums;
using AcademicResources.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AcademicResources.Infrastructure;

public static class WebExtensions
{
    public static UserContext ToUserContext(this ClaimsPrincipal principal) => new(
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!),
        principal.FindFirstValue(ClaimTypes.Name)!,
        Enum.Parse<UserRole>(principal.FindFirstValue(ClaimTypes.Role)!));
}


public class ServiceExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case BusinessRuleException ex:
                var tempData = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context.HttpContext);
                tempData["Error"] = ex.Message;
                var referer = context.HttpContext.Request.Headers.Referer.ToString();
                context.Result = !string.IsNullOrEmpty(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri)
                    && uri.Host == context.HttpContext.Request.Host.Host
                    ? new RedirectResult(uri.PathAndQuery)
                    : new RedirectToActionResult("Index", "Resources", null);
                context.ExceptionHandled = true;
                break;
            case ForbiddenException:
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                context.ExceptionHandled = true;
                break;
            case NotFoundException:
                context.Result = new NotFoundResult();
                context.ExceptionHandled = true;
                break;
        }
    }
}
