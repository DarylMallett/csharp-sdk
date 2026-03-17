using FluentAssertions;
using Mailchk.Models;
using Xunit;

namespace Mailchk.Tests.Models;

public class UsageInfoTests
{
    [Fact]
    public void UsageInfo_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var usage = new UsageInfo();

        // Assert
        usage.Plan.Should().BeEmpty();
        usage.Used.Should().Be(0);
        usage.Limit.Should().Be(0);
        usage.Remaining.Should().Be(0);
        usage.ResetDate.Should().BeEmpty();
    }

    [Fact]
    public void UsageInfo_ParameterizedConstructor_ShouldSetProperties()
    {
        // Arrange & Act
        var usage = new UsageInfo("pro", 750, 1000, 250, "2024-12-01T10:30:00");

        // Assert
        usage.Plan.Should().Be("pro");
        usage.Used.Should().Be(750);
        usage.Limit.Should().Be(1000);
        usage.Remaining.Should().Be(250);
        usage.ResetDate.Should().Be("2024-12-01T10:30:00");
    }

    [Fact]
    public void UsageInfo_ConstructorWithNulls_ShouldHandleGracefully()
    {
        // Arrange & Act
        var usage = new UsageInfo(null!, 100, 1000, 900, null!);

        // Assert
        usage.Plan.Should().BeEmpty();
        usage.ResetDate.Should().BeEmpty();
        usage.Used.Should().Be(100);
        usage.Limit.Should().Be(1000);
        usage.Remaining.Should().Be(900);
    }

    [Theory]
    [InlineData(750, 1000, 75.0)]
    [InlineData(500, 1000, 50.0)]
    [InlineData(1000, 1000, 100.0)]
    [InlineData(0, 1000, 0.0)]
    [InlineData(333, 1000, 33.3)]
    public void GetPercentageUsed_ShouldReturnCorrectPercentage(int used, int limit, double expected)
    {
        // Arrange
        var usage = new UsageInfo { Used = used, Limit = limit };

        // Act
        var percentage = usage.GetPercentageUsed();

        // Assert
        percentage.Should().BeApproximately(expected, 0.01);
    }

    [Fact]
    public void GetPercentageUsed_WhenLimitIsZero_ShouldReturnZero()
    {
        // Arrange
        var usage = new UsageInfo { Used = 100, Limit = 0 };

        // Act
        var percentage = usage.GetPercentageUsed();

        // Assert
        percentage.Should().Be(0.0);
    }

    [Theory]
    [InlineData(900, 1000, false)] // 90% - not nearly exhausted
    [InlineData(901, 1000, true)]  // 90.1% - nearly exhausted
    [InlineData(950, 1000, true)]  // 95% - nearly exhausted
    [InlineData(1000, 1000, true)] // 100% - nearly exhausted
    public void IsQuotaNearlyExhausted_ShouldReturnCorrectResult(int used, int limit, bool expected)
    {
        // Arrange
        var usage = new UsageInfo { Used = used, Limit = limit };

        // Act & Assert
        usage.IsQuotaNearlyExhausted().Should().Be(expected);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(0, true)]
    [InlineData(-1, true)]
    [InlineData(100, false)]
    public void IsQuotaExhausted_ShouldReturnCorrectResult(int remaining, bool expected)
    {
        // Arrange
        var usage = new UsageInfo { Remaining = remaining };

        // Act & Assert
        usage.IsQuotaExhausted().Should().Be(expected);
    }

    [Fact]
    public void GetResetDateTime_WithValidDate_ShouldParseCorrectly()
    {
        // Arrange
        var usage = new UsageInfo { ResetDate = "2024-12-01T10:30:00" };

        // Act
        var dateTime = usage.GetResetDateTime();

        // Assert
        dateTime.Should().NotBeNull();
        dateTime!.Value.Year.Should().Be(2024);
        dateTime.Value.Month.Should().Be(12);
        dateTime.Value.Day.Should().Be(1);
        dateTime.Value.Hour.Should().Be(10);
        dateTime.Value.Minute.Should().Be(30);
        dateTime.Value.Second.Should().Be(0);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-date")]
    [InlineData("2024-13-45")]
    [InlineData("not-a-date")]
    public void GetResetDateTime_WithInvalidDate_ShouldReturnNull(string invalidDate)
    {
        // Arrange
        var usage = new UsageInfo { ResetDate = invalidDate };

        // Act
        var dateTime = usage.GetResetDateTime();

        // Assert
        dateTime.Should().BeNull();
    }

    [Fact]
    public void GetResetDateTime_WithNullOrEmpty_ShouldReturnNull()
    {
        // Arrange
        var usage1 = new UsageInfo { ResetDate = "" };
        var usage2 = new UsageInfo { ResetDate = null! };

        // Act & Assert
        usage1.GetResetDateTime().Should().BeNull();
        usage2.GetResetDateTime().Should().BeNull();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var usage = new UsageInfo("business", 2500, 5000, 2500, "2024-12-15T09:00:00");

        // Act
        var toString = usage.ToString();

        // Assert
        toString.Should().Contain("Plan = \"business\"");
        toString.Should().Contain("Used = 2500");
        toString.Should().Contain("Limit = 5000");
        toString.Should().Contain("Remaining = 2500");
        toString.Should().Contain("ResetDate = \"2024-12-15T09:00:00\"");
        toString.Should().Contain("PercentageUsed = 50.0%");
    }

    [Fact]
    public void UsageInfo_Properties_ShouldBeSettable()
    {
        // Arrange
        var usage = new UsageInfo();

        // Act
        usage.Plan = "enterprise";
        usage.Used = 10000;
        usage.Limit = 50000;
        usage.Remaining = 40000;
        usage.ResetDate = "2024-12-31T23:59:59";

        // Assert
        usage.Plan.Should().Be("enterprise");
        usage.Used.Should().Be(10000);
        usage.Limit.Should().Be(50000);
        usage.Remaining.Should().Be(40000);
        usage.ResetDate.Should().Be("2024-12-31T23:59:59");
    }

    [Fact]
    public void UsageInfo_EdgeCases_ShouldHandleCorrectly()
    {
        // Test over-usage scenario
        var overUsage = new UsageInfo("pro", 1100, 1000, -100, "2024-12-01T10:30:00");
        overUsage.GetPercentageUsed().Should().Be(110.0);
        overUsage.IsQuotaNearlyExhausted().Should().BeTrue();
        overUsage.IsQuotaExhausted().Should().BeTrue();

        // Test unlimited scenario (high limits)
        var unlimited = new UsageInfo("unlimited", 999999, 1000000, 1, "2024-12-01T10:30:00");
        unlimited.GetPercentageUsed().Should().BeApproximately(99.9999, 0.001);
        unlimited.IsQuotaNearlyExhausted().Should().BeTrue();
        unlimited.IsQuotaExhausted().Should().BeFalse();
    }

    [Fact]
    public void UsageInfo_FreePlan_ShouldWorkCorrectly()
    {
        // Arrange
        var freePlan = new UsageInfo("free", 95, 100, 5, "2024-12-01T00:00:00");

        // Act & Assert
        freePlan.GetPercentageUsed().Should().Be(95.0);
        freePlan.IsQuotaNearlyExhausted().Should().BeTrue();
        freePlan.IsQuotaExhausted().Should().BeFalse();

        var exhaustedFree = new UsageInfo("free", 100, 100, 0, "2024-12-01T00:00:00");
        exhaustedFree.GetPercentageUsed().Should().Be(100.0);
        exhaustedFree.IsQuotaNearlyExhausted().Should().BeTrue();
        exhaustedFree.IsQuotaExhausted().Should().BeTrue();
    }
}