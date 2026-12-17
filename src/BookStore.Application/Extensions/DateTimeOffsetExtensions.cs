namespace BookStore.Application.Extensions;

public static class DateTimeOffsetExtensions
{
    public static DateOnly ToDateOnly(this DateTimeOffset date)
    {
        return DateOnly.FromDateTime(date.DateTime);
    }
}
