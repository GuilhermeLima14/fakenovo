using Watchdog.Domain.Entities;
using Watchdog.Domain.Enums;

namespace Watchdog.DomainTests.Entities;

public class AlertTests
{
    [Fact]
    public void ConstructorShouldCreateAlertWhenArgumentsAreValid()
    {
        var clientId = 1L;
        var transactionId = 10L;
        var ruleCode = RuleCode.DailyLimit;
        var severity = AlertSeverity.High;
        var createdAt = DateTime.UtcNow; ;

        var alert = new Alert(
            clientId,
            transactionId,
            ruleCode,
            severity,
            createdAt);

        Assert.Equal(clientId, alert.ClientId);
        Assert.Equal(transactionId, alert.TransactionId);
        Assert.Equal(ruleCode, alert.RuleCode);
        Assert.Equal(severity, alert.Severity);
        Assert.Equal(AlertStatus.New, alert.Status);
        Assert.Equal(createdAt, alert.CreatedAt);
        Assert.Null(alert.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ConstructorShouldThrowWhenClientIdIsInvalid(long invalidClientId)
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new Alert(
                invalidClientId,
                transactionId: 1,
                ruleCode: RuleCode.HighFrequency,
                severity: AlertSeverity.Low,
                createdAt: DateTime.UtcNow));

        Assert.Equal("clientId", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ConstructorShouldThrowWhenTransactionIdIsInvalid(long invalidTransactionId)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Alert(
                clientId: 1,
                invalidTransactionId,
                ruleCode: RuleCode.LargeAmount,
                severity: AlertSeverity.Medium,
                createdAt: DateTime.UtcNow));

        Assert.Equal("transactionId", exception.ParamName);
    }

    [Fact]
    public void MarkAsInReviewShouldChangeStatusFromNewToReview()
    {
        var alert = new Alert(
            clientId: 42,
            transactionId: 10,
            ruleCode: RuleCode.HighFrequency,
            severity: AlertSeverity.High,
            createdAt: DateTime.UtcNow);
        
        alert.MarkAsInReview();

        Assert.Equal(AlertStatus.Review, alert.Status);
    }

    [Fact]
    public void MarkAsInReviewShouldThrowWhenAlertIsNotNew()
    {
        // Arrange
        var alert = new Alert(
            clientId: 42,
            transactionId: 10,
            ruleCode: RuleCode.SuspiciousCountry,
            severity: AlertSeverity.High,
            createdAt: DateTime.UtcNow);
        
        alert.MarkAsInReview();

        Assert.Throws<InvalidOperationException>(() =>
            alert.MarkAsInReview());
    }

    [Fact]
    public void ResolveShouldSetStatusToResolvedAndResolvedAt()
    {
        // Arrange
        var alert = new Alert(
            clientId: 1,
            transactionId: 10,
            ruleCode: RuleCode.DailyLimit,
            severity: AlertSeverity.High,
            createdAt: DateTime.UtcNow);
        var resolvedAt = DateTime.UtcNow;

        alert.Resolve(resolvedAt);

        Assert.Equal(AlertStatus.Resolved, alert.Status);
        Assert.Equal(resolvedAt, alert.UpdatedAt);
    }

    [Fact]
    public void ResolveShouldAllowResolvingFromReview()
    {
        var alert = new Alert(
            clientId: 1,
            transactionId: 10,
            ruleCode: RuleCode.SuspiciousCountry,
            severity: AlertSeverity.High,
            createdAt: DateTime.UtcNow);
        alert.MarkAsInReview();

        alert.Resolve(DateTime.UtcNow);

        Assert.Equal(AlertStatus.Resolved, alert.Status);
    }

    [Fact]
    public void ResolveShouldThrowWhenAlreadyResolved()
    {
        var alert = new Alert(
            clientId: 1,
            transactionId: 32,
            ruleCode: RuleCode.HighFrequency,
            severity: AlertSeverity.High,
            createdAt: DateTime.UtcNow);
        alert.Resolve(DateTime.UtcNow);

        Assert.Throws<InvalidOperationException>(() =>
            alert.Resolve(DateTime.UtcNow.AddMinutes(1)));
    }
}
