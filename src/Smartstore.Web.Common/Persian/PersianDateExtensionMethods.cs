using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Smartstore.Web.Framework.Persian;

/// <summary>
/// Helpers for working with the Persian (Jalali) calendar and for converting
/// Persian formatted date strings to <see cref="DateTime"/>.
/// </summary>
public static class PersianDateExtensionMethods
{
    private static CultureInfo _culture;

    /// <summary>
    /// Gets a fa-IR <see cref="CultureInfo"/> that uses the Persian calendar and Persian month/day names.
    /// </summary>
    public static CultureInfo GetPersianCulture()
    {
        if (_culture == null)
        {
            var culture = (CultureInfo)CultureInfo.GetCultureInfo("fa-IR").Clone();
            var formatInfo = culture.DateTimeFormat;

            // Switch to the Persian calendar first, because setting the calendar may reset the patterns.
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

            var shortestDayNames = new[] { "ی", "د", "س", "چ", "پ", "ج", "ش" };
            var monthNames = new[]
            {
                "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
                "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند", ""
            };

            formatInfo.AbbreviatedDayNames = shortestDayNames;
            formatInfo.ShortestDayNames = shortestDayNames;
            formatInfo.DayNames = new[] { "یکشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه" };
            formatInfo.AbbreviatedMonthNames = monthNames;
            formatInfo.MonthNames = monthNames;
            formatInfo.MonthGenitiveNames = monthNames;
            formatInfo.AbbreviatedMonthGenitiveNames = monthNames;
            formatInfo.AMDesignator = "ق.ظ";
            formatInfo.PMDesignator = "ب.ظ";
            formatInfo.ShortDatePattern = "yyyy/MM/dd";
            formatInfo.ShortTimePattern = "HH:mm";
            formatInfo.LongDatePattern = "dddd, dd MMMM,yyyy";
            formatInfo.LongTimePattern = "HH:mm:ss";
            formatInfo.FullDateTimePattern = "yyyy/MM/dd HH:mm:ss";
            formatInfo.FirstDayOfWeek = DayOfWeek.Saturday;

            culture.NumberFormat.DigitSubstitution = DigitShapes.NativeNational;
            culture.NumberFormat.NumberNegativePattern = 0;

            _culture = culture;
        }

        return _culture;
    }

    public static string ToPeString(this DateTime date, string format = "yyyy/MM/dd HH:mm")
        => date.ToString(format, GetPersianCulture());

    /// <summary>
    /// Converts a Persian formatted date/time string (with either Persian or Latin digits) to a Gregorian <see cref="DateTime"/>.
    /// Returns <c>null</c> when the value cannot be parsed.
    /// </summary>
    public static DateTime? ConvertDateTime(string date)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            return null;
        }

        var persianCal = new PersianCalendar();
        try
        {
            // Convert Persian digits to English digits.
            date = date
                .Replace("۰", "0")
                .Replace("۱", "1")
                .Replace("۲", "2")
                .Replace("۳", "3")
                .Replace("۴", "4")
                .Replace("۵", "5")
                .Replace("۶", "6")
                .Replace("۷", "7")
                .Replace("۸", "8")
                .Replace("۹", "9");

            if (date.Length != 12)
            {
                List<string> splitDate = date.Split(new char[] { '/', '\\', '-', ' ', ':' }).ToList();
                splitDate.RemoveAll(x => string.IsNullOrEmpty(x.Trim()));
                if (splitDate.Count < 3)
                {
                    return null;
                }

                if (splitDate[0].Length == 4) { date = splitDate[0]; }
                else if (splitDate[0].Length == 2) { date = "13" + splitDate[0]; }

                int intyear1 = 0;
                int.TryParse(splitDate[0], out intyear1);
                int intMon1 = 0;
                int.TryParse(splitDate[1], out intMon1);
                int intDay1 = 0;
                int.TryParse(splitDate[2], out intDay1);
                int intHour1 = 0;
                if (splitDate.Count > 3)
                    int.TryParse(splitDate[3], out intHour1);
                int intMin1 = 0;
                if (splitDate.Count > 4)
                    int.TryParse(splitDate[4], out intMin1);
                int intsec = 0;
                if (splitDate.Count > 5)
                    int.TryParse(splitDate[5], out intsec);

                return persianCal.ToDateTime(intyear1, intMon1, intDay1, intHour1, intMin1, intsec, 0);
            }

            int intyear = int.Parse(date.Substring(0, 4));
            int intMon = int.Parse(date.Substring(4, 2));
            int intDay = int.Parse(date.Substring(6, 2));
            int intHour = int.Parse(date.Substring(8, 2));
            int intMin = int.Parse(date.Substring(10, 2));
            return persianCal.ToDateTime(intyear, intMon, intDay, intHour, intMin, 0, 0);
        }
        catch
        {
            return null;
        }
    }
}
