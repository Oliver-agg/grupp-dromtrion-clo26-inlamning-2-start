using System.Globalization;

namespace Recept.Services;

public static class WeekCalculator
{
    public static (DateOnly Monday, DateOnly Sunday) GetWeekRange(
        int year, int weekNumber)
    {
        if (weekNumber < 1 || weekNumber > ISOWeek.GetWeeksInYear(year))
        {
            throw new ArgumentException(
                $"År {year} har ingen vecka {weekNumber}.");
        }

        DateOnly monday = DateOnly.FromDateTime(
            ISOWeek.ToDateTime(year, weekNumber, DayOfWeek.Monday));

        return (monday, monday.AddDays(6));
    }

    public static (int Year, int Week, DateOnly Monday, DateOnly Sunday)
        GetWeekRange(DateOnly date)
    {
        DateTime dateTime = date.ToDateTime(TimeOnly.MinValue);

        int year = ISOWeek.GetYear(dateTime);
        int week = ISOWeek.GetWeekOfYear(dateTime);

        var range = GetWeekRange(year, week);

        return (year, week, range.Monday, range.Sunday);
    }
}