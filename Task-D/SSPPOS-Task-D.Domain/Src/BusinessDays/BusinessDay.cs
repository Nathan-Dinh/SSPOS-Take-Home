namespace SSPPOS_Task_D.Domain.Src.BusinessDays;

public static class BusinessDay
{
    public static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        return TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone)
            ? timeZone
            : TimeZoneInfo.Utc;
    }
    public static (DateTime StartUtc, DateTime EndUtc) Window(DateOnly businessDate, TimeZoneInfo timeZone, TimeOnly cutoff)
    {
        var nextBusinessDate = businessDate.AddDays(1);
        var startUtc = LocalToUtc(businessDate, cutoff, timeZone);
        var endUtc = LocalToUtc(nextBusinessDate, cutoff, timeZone);
        return (startUtc, endUtc);
    }
    private static DateTime LocalToUtc(DateOnly date, TimeOnly time, TimeZoneInfo timeZone)
    {
        var localTime = date.ToDateTime(time);
        while (timeZone.IsInvalidTime(localTime))
            localTime = localTime.AddMinutes(30);
        return TimeZoneInfo.ConvertTimeToUtc(localTime, timeZone);
    }
}
