using FluentAssertions;
using Mailchk.Models;
using Xunit;

namespace Mailchk.Tests.Models;

public class BulkValidationResultTests
{
    [Fact]
    public void BulkValidationResult_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var result = new BulkValidationResult();

        // Assert
        result.Total.Should().Be(0);
        result.Valid.Should().Be(0);
        result.Invalid.Should().Be(0);
        result.Disposable.Should().Be(0);
        result.Results.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void BulkValidationResult_ParameterizedConstructor_ShouldSetProperties()
    {
        // Arrange
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "test1@example.com", Valid = true },
            new() { Email = "test2@tempmail.com", Valid = false, Disposable = true }
        };

        // Act
        var result = new BulkValidationResult(2, 1, 1, 1, validationResults);

        // Assert
        result.Total.Should().Be(2);
        result.Valid.Should().Be(1);
        result.Invalid.Should().Be(1);
        result.Disposable.Should().Be(1);
        result.Results.Should().HaveCount(2);
        result.Results.Should().BeEquivalentTo(validationResults);
    }

    [Fact]
    public void BulkValidationResult_ConstructorWithNullResults_ShouldCreateEmptyList()
    {
        // Arrange & Act
        var result = new BulkValidationResult(0, 0, 0, 0, null!);

        // Assert
        result.Results.Should().NotBeNull().And.BeEmpty();
    }

    [Theory]
    [InlineData(100, 75, 75.0)]
    [InlineData(100, 100, 100.0)]
    [InlineData(100, 0, 0.0)]
    [InlineData(50, 25, 50.0)]
    [InlineData(1, 1, 100.0)]
    public void GetValidPercentage_ShouldReturnCorrectPercentage(int total, int valid, double expected)
    {
        // Arrange
        var result = new BulkValidationResult { Total = total, Valid = valid };

        // Act
        var percentage = result.GetValidPercentage();

        // Assert
        percentage.Should().BeApproximately(expected, 0.01);
    }

    [Fact]
    public void GetValidPercentage_WhenTotalIsZero_ShouldReturnZero()
    {
        // Arrange
        var result = new BulkValidationResult { Total = 0, Valid = 5 };

        // Act
        var percentage = result.GetValidPercentage();

        // Assert
        percentage.Should().Be(0.0);
    }

    [Theory]
    [InlineData(100, 25, 25.0)]
    [InlineData(100, 100, 100.0)]
    [InlineData(100, 0, 0.0)]
    [InlineData(50, 10, 20.0)]
    [InlineData(3, 1, 33.333333)]
    public void GetDisposablePercentage_ShouldReturnCorrectPercentage(int total, int disposable, double expected)
    {
        // Arrange
        var result = new BulkValidationResult { Total = total, Disposable = disposable };

        // Act
        var percentage = result.GetDisposablePercentage();

        // Assert
        percentage.Should().BeApproximately(expected, 0.01);
    }

    [Fact]
    public void GetDisposablePercentage_WhenTotalIsZero_ShouldReturnZero()
    {
        // Arrange
        var result = new BulkValidationResult { Total = 0, Disposable = 10 };

        // Act
        var percentage = result.GetDisposablePercentage();

        // Assert
        percentage.Should().Be(0.0);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var result = new BulkValidationResult
        {
            Total = 100,
            Valid = 75,
            Invalid = 25,
            Disposable = 10
        };

        // Act
        var toString = result.ToString();

        // Assert
        toString.Should().Contain("Total = 100");
        toString.Should().Contain("Valid = 75");
        toString.Should().Contain("Invalid = 25");
        toString.Should().Contain("Disposable = 10");
        toString.Should().Contain("ValidPercentage = 75.0%");
    }

    [Fact]
    public void BulkValidationResult_Properties_ShouldBeSettable()
    {
        // Arrange
        var result = new BulkValidationResult();
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "test@example.com", Valid = true }
        };

        // Act
        result.Total = 10;
        result.Valid = 8;
        result.Invalid = 2;
        result.Disposable = 1;
        result.Results = validationResults;

        // Assert
        result.Total.Should().Be(10);
        result.Valid.Should().Be(8);
        result.Invalid.Should().Be(2);
        result.Disposable.Should().Be(1);
        result.Results.Should().BeEquivalentTo(validationResults);
    }

    [Fact]
    public void BulkValidationResult_WithRealData_ShouldCalculateCorrectly()
    {
        // Arrange
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "valid@gmail.com", Valid = true, Disposable = false },
            new() { Email = "valid2@company.com", Valid = true, Disposable = false },
            new() { Email = "temp@tempmail.com", Valid = false, Disposable = true },
            new() { Email = "invalid@fake.xyz", Valid = false, Disposable = false }
        };

        // Act
        var result = new BulkValidationResult(4, 2, 2, 1, validationResults);

        // Assert
        result.Total.Should().Be(4);
        result.Valid.Should().Be(2);
        result.Invalid.Should().Be(2);
        result.Disposable.Should().Be(1);
        result.Results.Should().HaveCount(4);

        result.GetValidPercentage().Should().BeApproximately(50.0, 0.01);
        result.GetDisposablePercentage().Should().BeApproximately(25.0, 0.01);
    }

    [Fact]
    public void BulkValidationResult_EdgeCase_AllValid()
    {
        // Arrange & Act
        var result = new BulkValidationResult(5, 5, 0, 0, new List<ValidationResult>());

        // Assert
        result.GetValidPercentage().Should().Be(100.0);
        result.GetDisposablePercentage().Should().Be(0.0);
    }

    [Fact]
    public void BulkValidationResult_EdgeCase_AllInvalid()
    {
        // Arrange & Act
        var result = new BulkValidationResult(3, 0, 3, 2, new List<ValidationResult>());

        // Assert
        result.GetValidPercentage().Should().Be(0.0);
        result.GetDisposablePercentage().Should().BeApproximately(66.67, 0.01);
    }
}