
namespace System;

public static class DateTimeQuarterExtensions
{
    /// <summary>
    /// Determine the quarter (1 to 4)
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static int GetQuarter(this DateTime date) =>
        (date.Month - 1) / 3 + 1;

    /// <summary>
    /// Get the first day of the current quarter
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static DateTime GetStartOfQuarter(this DateTime date)
    {
        int startMonth = (date.GetQuarter() - 1) * 3 + 1;
        return new DateTime(date.Year, startMonth, 1, 0, 0, 0, date.Kind);
    }

    /// <summary>
    /// Get the last day of the current quarter
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static DateTime GetEndOfQuarter(this DateTime date) =>
        date.GetStartOfQuarter().AddMonths(3).AddDays(-1);

    /// <summary>
    /// Get the previous quarter number (1 to 4)
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static int GetLastQuarter(this DateTime date) =>
        date.AddMonths(-3).GetQuarter();

    /// <summary>
    /// Get the first and last day of the previous quarter
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static DateTime GetStartOfLastQuarter(this DateTime date) =>
        date.GetStartOfQuarter().AddMonths(-3);

    public static DateTime GetEndOfLastQuarter(this DateTime date) =>
        date.GetStartOfQuarter().AddDays(-1);
}