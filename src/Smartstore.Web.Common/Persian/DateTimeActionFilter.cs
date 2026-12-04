using System.Globalization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Smartstore.Web.Framework.Persian;

/// <summary>
/// Switches the current request culture to the Persian culture (Jalali calendar)
/// when the working language is Persian.
/// </summary>
public class DateTimeActionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (PersianCulture.IsPersianCulture())
        {
            var culture = PersianDateExtensionMethods.GetPersianCulture();
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Nothing to do.
    }
}
