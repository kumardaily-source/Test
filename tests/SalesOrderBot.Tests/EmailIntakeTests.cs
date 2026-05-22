using Xunit;

namespace SalesOrderBot.Tests;

public class EmailIntakeTests
{
    private readonly EmailIntake _sut = new();

    [Fact(DisplayName = "TC-001 Process standard template email")]
    public void TC_001_ProcessStandardTemplateEmail()
    {
        var body = "PO Number: 1001\nCustomer: Acme\nShip-to Country: DE\nMaterial: M-1\nQuantity: 5";
        Assert.True(_sut.IsStandardTemplate(body));
    }

    [Fact(DisplayName = "TC-002 Reject free-text email")]
    public void TC_002_RejectFreeTextEmail()
    {
        var body = "Hi team, please raise an order for 5 widgets to Germany. Thanks.";
        Assert.True(_sut.IsFreeTextEmail(body));
    }

    [Fact(DisplayName = "TC-003 Accept simplified two-column template")]
    public void TC_003_AcceptSimplifiedTwoColumnTemplate()
    {
        var body = "PO Number: 1\nCustomer: A\nCountry: DE\nMaterial: M\nQuantity: 1";
        Assert.True(_sut.IsSimplifiedTwoColumnTemplate(body));
    }

    [Fact(DisplayName = "TC-004 Handle missing required section")]
    public void TC_004_HandleMissingRequiredSection()
    {
        var body = "PO Number: 1001\nCustomer: Acme"; // no ship-to / material / quantity
        var outcome = _sut.ValidateRequiredSections(body);
        Assert.False(outcome.IsValid);
        Assert.NotEmpty(outcome.Errors);
    }

    [Fact(DisplayName = "TC-038 Reject multi-column unreadable layout")]
    public void TC_038_RejectMultiColumnUnreadableLayout()
    {
        Assert.True(_sut.IsUnreadableMultiColumnLayout("col1 ||| col2 ||| col3"));
    }
}
