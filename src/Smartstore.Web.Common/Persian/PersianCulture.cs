using System;
using System.Globalization;
using Smartstore.Core;
using Smartstore.Engine;

namespace Smartstore.Web.Framework.Persian;

/// <summary>
/// A fa-IR <see cref="CultureInfo"/> that uses the Persian (Jalali) calendar.
/// </summary>
public class PersianCulture : CultureInfo
{
    public PersianCulture()
        : this("fa-IR")
    {
    }

    public PersianCulture(string cultureName)
        : base(cultureName, useUserOverride: true)
    {
        var formatInfo = DateTimeFormat;
        if (formatInfo.Calendar is not PersianCalendar)
        {
            try
            {
                formatInfo.Calendar = new PersianCalendar();
            }
            catch
            {
                // Keep the culture's default calendar if the switch is not supported.
            }
        }
    }

    public static DateTime PersianToGregorianUS(DateTime faDate)
        => new PersianCalendar().ToDateTime(faDate.Year, faDate.Month, faDate.Day, faDate.Hour, faDate.Minute, faDate.Second, faDate.Millisecond);

    /// <summary>
    /// Gets a value indicating whether the current working language is Persian (fa-IR).
    /// </summary>
    public static bool IsPersianCulture()
    {
        var services = EngineContext.Current?.ResolveService<ICommonServices>();
        var language = services?.WorkContext?.WorkingLanguage;
        return language != null && language.LanguageCulture == "fa-IR";
    }
}
