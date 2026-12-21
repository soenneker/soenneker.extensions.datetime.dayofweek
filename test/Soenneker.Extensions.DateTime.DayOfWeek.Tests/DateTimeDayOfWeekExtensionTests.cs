using AwesomeAssertions;

namespace Soenneker.Extensions.DateTime.DayOfWeek.Tests;

public class DateTimeDayOfWeekExtensionTests
{
    [Test]
    public void ToStartOfNextTzDayOfWeek_advances_through_a_midnight_gap()
    {
        System.TimeZoneInfo saoPaulo = System.TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        var beforeTransition = new System.DateTime(2018, 11, 3, 12, 0, 0, System.DateTimeKind.Utc);

        System.DateTime result = beforeTransition.ToStartOfNextTzDayOfWeek(System.DayOfWeek.Sunday, saoPaulo);
        System.DateTime localResult = System.TimeZoneInfo.ConvertTimeFromUtc(result, saoPaulo);

        localResult.Should().Be(new System.DateTime(2018, 11, 4, 1, 0, 0, System.DateTimeKind.Unspecified));
    }

    [Test]
    [Arguments(System.DayOfWeek.Monday)]
    [Arguments(System.DayOfWeek.Tuesday)]
    [Arguments(System.DayOfWeek.Wednesday)]
    [Arguments(System.DayOfWeek.Thursday)]
    [Arguments(System.DayOfWeek.Friday)]
    [Arguments(System.DayOfWeek.Saturday)]
    [Arguments(System.DayOfWeek.Sunday)]
    public void ToPreviousDayOfWeek_ReturnsCorrectDate(System.DayOfWeek dayOfWeek)
    {
        // Arrange
        var referenceDate = new System.DateTime(2024, 4, 15); // This is a Monday
        System.DateTime expectedDate = referenceDate.AddDays(-7 + ((int)dayOfWeek + 6) % 7); // Logic to find previous week's day

        // Act
        System.DateTime result = referenceDate.ToPreviousDayOfWeek(dayOfWeek);

        // Assert
        result.Should().Be(expectedDate);
    }

    [Test]
    [Arguments(System.DayOfWeek.Monday)]
    [Arguments(System.DayOfWeek.Tuesday)]
    [Arguments(System.DayOfWeek.Wednesday)]
    [Arguments(System.DayOfWeek.Thursday)]
    [Arguments(System.DayOfWeek.Friday)]
    [Arguments(System.DayOfWeek.Saturday)]
    [Arguments(System.DayOfWeek.Sunday)]
    public void ToNextDayOfWeek_ReturnsCorrectDate(System.DayOfWeek dayOfWeek)
    {
        // Arrange
        var referenceDate = new System.DateTime(2024, 4, 15); // This is a Monday
        int daysUntilNext = (7 - (int)referenceDate.DayOfWeek + (int)dayOfWeek) % 7;
        daysUntilNext = daysUntilNext == 0 ? 7 : daysUntilNext; // Ensure we move to next week if it's the same day
        System.DateTime expectedDate = referenceDate.AddDays(daysUntilNext);

        // Act
        System.DateTime result = referenceDate.ToNextDayOfWeek(dayOfWeek);

        // Assert
        result.Should().Be(expectedDate);
    }

    [Test]
    public void Boundary_cache_distinguishes_zones_with_the_same_id()
    {
        var instant = new System.DateTime(2024, 1, 2, 12, 0, 0, System.DateTimeKind.Utc);
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(1), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(2), "Test", "Test");

        foreach (var zone in new[] { first, first, second, second, first })
        {
            var result = instant.ToStartOfPreviousTzDayOfWeek(System.DayOfWeek.Monday, zone);
            var midnight = new System.DateTime(2024, 1, 1);
            if (result.Ticks != midnight.Ticks - zone.BaseUtcOffset.Ticks || result.Kind != System.DateTimeKind.Utc)
                throw new System.InvalidOperationException("Incorrect UTC boundary for the supplied zone.");
        }
    }
}
