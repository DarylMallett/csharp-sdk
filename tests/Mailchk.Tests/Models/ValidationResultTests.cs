using FluentAssertions;
using Mailchk.Models;
using Xunit;

namespace Mailchk.Tests.Models;

public class ValidationResultTests
{
    [Fact]
    public void ValidationResult_DefaultValues_ShouldBeInitialized()
    {
        // Arrange & Act
        var result = new ValidationResult();

        // Assert
        result.Email.Should().BeEmpty();
        result.Domain.Should().BeEmpty();
        result.Valid.Should().BeFalse();
        result.Disposable.Should().BeFalse();
        result.ScamDomain.Should().BeFalse();
        result.MxExists.Should().BeFalse();
        result.MxRecords.Should().NotBeNull().And.BeEmpty();
        result.BlacklistedMx.Should().BeFalse();
        result.FreeEmail.Should().BeFalse();
        result.DidYouMean.Should().BeEmpty();
        result.RiskScore.Should().BeEmpty();
        result.RiskFactors.Should().NotBeNull().And.BeEmpty();
        result.Reason.Should().BeNull();
        result.EmailProvider.Should().BeNull();
        result.DeliverabilityScore.Should().Be(0);
        result.Spf.Should().BeEmpty();
        result.Dmarc.Should().BeEmpty();
        result.NormalizedEmail.Should().BeEmpty();
        result.IsAliased.Should().BeFalse();
        result.AliasType.Should().BeNull();
    }

    [Fact]
    public void IsSafe_WhenValidAndLowRisk_ShouldReturnTrue()
    {
        // Arrange
        var result = new ValidationResult
        {
            Valid = true,
            RiskScore = "low"
        };

        // Act & Assert
        result.IsSafe().Should().BeTrue();
    }

    [Fact]
    public void IsSafe_WhenValidAndMediumRisk_ShouldReturnTrue()
    {
        // Arrange
        var result = new ValidationResult
        {
            Valid = true,
            RiskScore = "medium"
        };

        // Act & Assert
        result.IsSafe().Should().BeTrue();
    }

    [Fact]
    public void IsSafe_WhenValidAndHighRisk_ShouldReturnFalse()
    {
        // Arrange
        var result = new ValidationResult
        {
            Valid = true,
            RiskScore = "high"
        };

        // Act & Assert
        result.IsSafe().Should().BeFalse();
    }

    [Fact]
    public void IsSafe_WhenInvalid_ShouldReturnFalse()
    {
        // Arrange
        var result = new ValidationResult
        {
            Valid = false,
            RiskScore = "low"
        };

        // Act & Assert
        result.IsSafe().Should().BeFalse();
    }

    [Theory]
    [InlineData("high", true)]
    [InlineData("critical", true)]
    [InlineData("medium", false)]
    [InlineData("low", false)]
    [InlineData("", false)]
    public void IsHighRisk_ShouldReturnExpectedResult(string riskScore, bool expected)
    {
        // Arrange
        var result = new ValidationResult { RiskScore = riskScore };

        // Act & Assert
        result.IsHighRisk().Should().Be(expected);
    }

    [Theory]
    [InlineData(50, true)]
    [InlineData(75, true)]
    [InlineData(49, false)]
    [InlineData(0, false)]
    public void IsDeliverable_WithDefaultThreshold_ShouldReturnExpectedResult(int score, bool expected)
    {
        // Arrange
        var result = new ValidationResult { DeliverabilityScore = score };

        // Act & Assert
        result.IsDeliverable().Should().Be(expected);
    }

    [Theory]
    [InlineData(80, 70, true)]
    [InlineData(80, 85, false)]
    [InlineData(90, 90, true)]
    public void IsDeliverable_WithCustomThreshold_ShouldReturnExpectedResult(int score, int threshold, bool expected)
    {
        // Arrange
        var result = new ValidationResult { DeliverabilityScore = score };

        // Act & Assert
        result.IsDeliverable(threshold).Should().Be(expected);
    }

    [Theory]
    [InlineData("pass", "pass", true)]
    [InlineData("pass", "fail", false)]
    [InlineData("fail", "pass", false)]
    [InlineData("fail", "fail", false)]
    [InlineData("none", "none", false)]
    [InlineData("", "", false)]
    public void HasValidAuth_ShouldReturnExpectedResult(string spf, string dmarc, bool expected)
    {
        // Arrange
        var result = new ValidationResult
        {
            Spf = spf,
            Dmarc = dmarc
        };

        // Act & Assert
        result.HasValidAuth().Should().Be(expected);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var result = new ValidationResult
        {
            Email = "test@example.com",
            Valid = true,
            Disposable = false,
            RiskScore = "low",
            DeliverabilityScore = 95
        };

        // Act
        var toString = result.ToString();

        // Assert
        toString.Should().Contain("test@example.com");
        toString.Should().Contain("Valid = True");
        toString.Should().Contain("Disposable = False");
        toString.Should().Contain("RiskScore = \"low\"");
        toString.Should().Contain("DeliverabilityScore = 95");
    }

    [Fact]
    public void ValidationResult_WithComplexData_ShouldMaintainAllProperties()
    {
        // Arrange
        var mxRecords = new List<MxRecord>
        {
            new("mail1.example.com", 10),
            new("mail2.example.com", 20)
        };

        var riskFactors = new List<string> { "disposable_domain", "suspicious_pattern" };

        var result = new ValidationResult
        {
            Email = "user+tag@gmail.com",
            Domain = "gmail.com",
            Valid = true,
            Disposable = false,
            ScamDomain = false,
            MxExists = true,
            MxRecords = mxRecords,
            BlacklistedMx = false,
            FreeEmail = true,
            DidYouMean = "",
            RiskScore = "medium",
            RiskFactors = riskFactors,
            Reason = null,
            EmailProvider = "Gmail",
            DeliverabilityScore = 85,
            Spf = "pass",
            Dmarc = "pass",
            NormalizedEmail = "user@gmail.com",
            IsAliased = true,
            AliasType = "plus_addressing"
        };

        // Act & Assert
        result.Email.Should().Be("user+tag@gmail.com");
        result.Domain.Should().Be("gmail.com");
        result.Valid.Should().BeTrue();
        result.Disposable.Should().BeFalse();
        result.ScamDomain.Should().BeFalse();
        result.MxExists.Should().BeTrue();
        result.MxRecords.Should().HaveCount(2);
        result.MxRecords[0].Exchange.Should().Be("mail1.example.com");
        result.MxRecords[0].Priority.Should().Be(10);
        result.BlacklistedMx.Should().BeFalse();
        result.FreeEmail.Should().BeTrue();
        result.DidYouMean.Should().BeEmpty();
        result.RiskScore.Should().Be("medium");
        result.RiskFactors.Should().HaveCount(2);
        result.RiskFactors.Should().Contain("disposable_domain");
        result.RiskFactors.Should().Contain("suspicious_pattern");
        result.Reason.Should().BeNull();
        result.EmailProvider.Should().Be("Gmail");
        result.DeliverabilityScore.Should().Be(85);
        result.Spf.Should().Be("pass");
        result.Dmarc.Should().Be("pass");
        result.NormalizedEmail.Should().Be("user@gmail.com");
        result.IsAliased.Should().BeTrue();
        result.AliasType.Should().Be("plus_addressing");

        // Test helper methods
        result.IsSafe().Should().BeTrue();
        result.IsHighRisk().Should().BeFalse();
        result.IsDeliverable().Should().BeTrue();
        result.IsDeliverable(90).Should().BeFalse();
        result.HasValidAuth().Should().BeTrue();
    }
}