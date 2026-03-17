using FluentAssertions;
using Mailchk.Exceptions;
using Mailchk.Models;
using System.Net;
using System.Text.Json;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace Mailchk.Tests.Integration;

public class MailchkClientIntegrationTests : IDisposable
{
    private readonly WireMockServer _server;
    private readonly MailchkClient _client;
    private readonly string _baseUrl;

    public MailchkClientIntegrationTests()
    {
        _server = WireMockServer.Start();
        _baseUrl = _server.Urls[0];
        _client = new MailchkClient("test-api-key", _baseUrl);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _server?.Stop();
        _server?.Dispose();
    }

    [Fact]
    public async Task ValidateAsync_WithValidEmail_ShouldReturnValidationResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "user@example.com",
            domain = "example.com",
            valid = true,
            disposable = false,
            scam_domain = false,
            mx_exists = true,
            mx_records = new[]
            {
                new { exchange = "mail.example.com", priority = 10 },
                new { exchange = "mail2.example.com", priority = 20 }
            },
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "low",
            risk_factors = new string[0],
            reason = (string?)null,
            email_provider = "Custom",
            deliverability_score = 95,
            spf = "pass",
            dmarc = "pass",
            normalized_email = "user@example.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create()
                .WithPath("/check")
                .WithMethod("POST")
                .WithHeader("X-API-Key", "test-api-key")
                .WithHeader("Content-Type", "application/json"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.ValidateAsync("user@example.com");

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be("user@example.com");
        result.Domain.Should().Be("example.com");
        result.Valid.Should().BeTrue();
        result.Disposable.Should().BeFalse();
        result.ScamDomain.Should().BeFalse();
        result.MxExists.Should().BeTrue();
        result.MxRecords.Should().HaveCount(2);
        result.MxRecords[0].Exchange.Should().Be("mail.example.com");
        result.MxRecords[0].Priority.Should().Be(10);
        result.BlacklistedMx.Should().BeFalse();
        result.FreeEmail.Should().BeFalse();
        result.DidYouMean.Should().BeEmpty();
        result.RiskScore.Should().Be("low");
        result.RiskFactors.Should().BeEmpty();
        result.Reason.Should().BeNull();
        result.EmailProvider.Should().Be("Custom");
        result.DeliverabilityScore.Should().Be(95);
        result.Spf.Should().Be("pass");
        result.Dmarc.Should().Be("pass");
        result.NormalizedEmail.Should().Be("user@example.com");
        result.IsAliased.Should().BeFalse();
        result.AliasType.Should().BeNull();

        // Test helper methods
        result.IsSafe().Should().BeTrue();
        result.IsHighRisk().Should().BeFalse();
        result.IsDeliverable().Should().BeTrue();
        result.HasValidAuth().Should().BeTrue();
    }

    [Fact]
    public async Task ValidateAsync_WithDisposableEmail_ShouldReturnDisposableResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "temp@tempmail.com",
            domain = "tempmail.com",
            valid = false,
            disposable = true,
            scam_domain = false,
            mx_exists = true,
            mx_records = new object[0],
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "critical",
            risk_factors = new[] { "disposable_domain" },
            reason = "Disposable email provider",
            email_provider = "TempMail",
            deliverability_score = 10,
            spf = "none",
            dmarc = "none",
            normalized_email = "temp@tempmail.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.ValidateAsync("temp@tempmail.com");

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be("temp@tempmail.com");
        result.Valid.Should().BeFalse();
        result.Disposable.Should().BeTrue();
        result.RiskScore.Should().Be("critical");
        result.RiskFactors.Should().Contain("disposable_domain");
        result.Reason.Should().Be("Disposable email provider");
        result.DeliverabilityScore.Should().Be(10);

        // Test helper methods
        result.IsSafe().Should().BeFalse();
        result.IsHighRisk().Should().BeTrue();
        result.IsDeliverable().Should().BeFalse();
        result.HasValidAuth().Should().BeFalse();
    }

    [Fact]
    public async Task ValidateBulkAsync_WithMultipleEmails_ShouldReturnBulkResult()
    {
        // Arrange
        var expectedResponse = new
        {
            total = 3,
            valid = 2,
            invalid = 1,
            disposable = 1,
            results = new[]
            {
                new
                {
                    email = "user1@gmail.com",
                    domain = "gmail.com",
                    valid = true,
                    disposable = false,
                    scam_domain = false,
                    mx_exists = true,
                    mx_records = new object[0],
                    blacklisted_mx = false,
                    free_email = true,
                    did_you_mean = "",
                    risk_score = "low",
                    risk_factors = new[] { "free_provider" },
                    reason = (string?)null,
                    email_provider = "Gmail",
                    deliverability_score = 90,
                    spf = "pass",
                    dmarc = "pass",
                    normalized_email = "user1@gmail.com",
                    is_aliased = false,
                    alias_type = (string?)null
                },
                new
                {
                    email = "user2@company.com",
                    domain = "company.com",
                    valid = true,
                    disposable = false,
                    scam_domain = false,
                    mx_exists = true,
                    mx_records = new object[0],
                    blacklisted_mx = false,
                    free_email = false,
                    did_you_mean = "",
                    risk_score = "low",
                    risk_factors = new string[0],
                    reason = (string?)null,
                    email_provider = "Custom",
                    deliverability_score = 95,
                    spf = "pass",
                    dmarc = "fail",
                    normalized_email = "user2@company.com",
                    is_aliased = false,
                    alias_type = (string?)null
                },
                new
                {
                    email = "invalid@tempmail.org",
                    domain = "tempmail.org",
                    valid = false,
                    disposable = true,
                    scam_domain = false,
                    mx_exists = false,
                    mx_records = new object[0],
                    blacklisted_mx = false,
                    free_email = false,
                    did_you_mean = "",
                    risk_score = "critical",
                    risk_factors = new[] { "disposable_domain", "no_mx_records" },
                    reason = "No MX records found",
                    email_provider = (string?)null,
                    deliverability_score = 5,
                    spf = "none",
                    dmarc = "none",
                    normalized_email = "invalid@tempmail.org",
                    is_aliased = false,
                    alias_type = (string?)null
                }
            }
        };

        _server
            .Given(Request.Create().WithPath("/check/bulk").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var emails = new[] { "user1@gmail.com", "user2@company.com", "invalid@tempmail.org" };
        var result = await _client.ValidateBulkAsync(emails);

        // Assert
        result.Should().NotBeNull();
        result.Total.Should().Be(3);
        result.Valid.Should().Be(2);
        result.Invalid.Should().Be(1);
        result.Disposable.Should().Be(1);
        result.Results.Should().HaveCount(3);

        result.GetValidPercentage().Should().BeApproximately(66.67, 0.01);
        result.GetDisposablePercentage().Should().BeApproximately(33.33, 0.01);

        // Check individual results
        var firstResult = result.Results[0];
        firstResult.Email.Should().Be("user1@gmail.com");
        firstResult.Valid.Should().BeTrue();
        firstResult.FreeEmail.Should().BeTrue();

        var secondResult = result.Results[1];
        secondResult.Email.Should().Be("user2@company.com");
        secondResult.Valid.Should().BeTrue();
        secondResult.FreeEmail.Should().BeFalse();

        var thirdResult = result.Results[2];
        thirdResult.Email.Should().Be("invalid@tempmail.org");
        thirdResult.Valid.Should().BeFalse();
        thirdResult.Disposable.Should().BeTrue();
    }

    [Fact]
    public async Task GetUsageAsync_ShouldReturnUsageInfo()
    {
        // Arrange
        var expectedResponse = new
        {
            plan = "pro",
            used = 750,
            limit = 1000,
            remaining = 250,
            reset_date = "2024-12-01T10:30:00"
        };

        _server
            .Given(Request.Create().WithPath("/usage").WithMethod("GET"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.GetUsageAsync();

        // Assert
        result.Should().NotBeNull();
        result.Plan.Should().Be("pro");
        result.Used.Should().Be(750);
        result.Limit.Should().Be(1000);
        result.Remaining.Should().Be(250);
        result.ResetDate.Should().Be("2024-12-01T10:30:00");

        result.GetPercentageUsed().Should().BeApproximately(75.0, 0.01);
        result.IsQuotaNearlyExhausted().Should().BeFalse();
        result.IsQuotaExhausted().Should().BeFalse();
    }

    [Fact]
    public async Task ValidateAsync_WhenUnauthorized_ShouldThrowAuthenticationException()
    {
        // Arrange
        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Unauthorized)
                .WithBodyAsJson(new { error = "Invalid API key", code = "AUTHENTICATION_FAILED" }));

        // Act & Assert
        await _client.Invoking(c => c.ValidateAsync("test@example.com"))
            .Should().ThrowAsync<AuthenticationException>()
            .WithMessage("Invalid API key or unauthorized access");
    }

    [Fact]
    public async Task ValidateAsync_WhenRateLimited_ShouldThrowRateLimitException()
    {
        // Arrange
        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.TooManyRequests)
                .WithHeader("Retry-After", "60")
                .WithBodyAsJson(new { error = "Rate limit exceeded", code = "RATE_LIMIT_EXCEEDED" }));

        // Act & Assert
        var exception = await _client.Invoking(c => c.ValidateAsync("test@example.com"))
            .Should().ThrowAsync<RateLimitException>();
        
        exception.Which.RetryAfter.Should().Be(60);
    }

    [Fact]
    public async Task ValidateAsync_WhenBadRequest_ShouldThrowValidationException()
    {
        // Arrange
        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.BadRequest)
                .WithBodyAsJson(new { message = "Invalid email format", code = "VALIDATION_ERROR" }));

        // Act & Assert
        await _client.Invoking(c => c.ValidateAsync("invalid-email"))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("Invalid email format");
    }

    [Fact]
    public async Task ValidateAsync_WhenServerError_ShouldThrowApiException()
    {
        // Arrange
        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.InternalServerError)
                .WithBodyAsJson(new { error = "Internal server error" }));

        // Act & Assert
        var exception = await _client.Invoking(c => c.ValidateAsync("test@example.com"))
            .Should().ThrowAsync<ApiException>();
        
        exception.Which.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task IsDisposableAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "temp@tempmail.com",
            domain = "tempmail.com",
            valid = false,
            disposable = true,
            scam_domain = false,
            mx_exists = false,
            mx_records = new object[0],
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "critical",
            risk_factors = new[] { "disposable_domain" },
            reason = "Disposable email provider",
            email_provider = (string?)null,
            deliverability_score = 5,
            spf = "none",
            dmarc = "none",
            normalized_email = "temp@tempmail.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.IsDisposableAsync("temp@tempmail.com");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task IsValidAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "user@example.com",
            domain = "example.com",
            valid = true,
            disposable = false,
            scam_domain = false,
            mx_exists = true,
            mx_records = new object[0],
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "low",
            risk_factors = new string[0],
            reason = (string?)null,
            email_provider = "Custom",
            deliverability_score = 95,
            spf = "pass",
            dmarc = "pass",
            normalized_email = "user@example.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.IsValidAsync("user@example.com");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetRiskScoreAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "test@example.com",
            domain = "example.com",
            valid = true,
            disposable = false,
            scam_domain = false,
            mx_exists = true,
            mx_records = new object[0],
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "medium",
            risk_factors = new[] { "role_account" },
            reason = (string?)null,
            email_provider = (string?)null,
            deliverability_score = 70,
            spf = "pass",
            dmarc = "pass",
            normalized_email = "test@example.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.GetRiskScoreAsync("test@example.com");

        // Assert
        result.Should().Be("medium");
    }

    [Fact]
    public async Task GetDeliverabilityScoreAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var expectedResponse = new
        {
            email = "test@example.com",
            domain = "example.com",
            valid = true,
            disposable = false,
            scam_domain = false,
            mx_exists = true,
            mx_records = new object[0],
            blacklisted_mx = false,
            free_email = false,
            did_you_mean = "",
            risk_score = "low",
            risk_factors = new string[0],
            reason = (string?)null,
            email_provider = (string?)null,
            deliverability_score = 85,
            spf = "pass",
            dmarc = "pass",
            normalized_email = "test@example.com",
            is_aliased = false,
            alias_type = (string?)null
        };

        _server
            .Given(Request.Create().WithPath("/check").WithMethod("POST"))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(expectedResponse));

        // Act
        var result = await _client.GetDeliverabilityScoreAsync("test@example.com");

        // Assert
        result.Should().Be(85);
    }
}