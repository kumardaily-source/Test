using Xunit;
using static SalesOrderBot.IntakeChannelPolicy;

namespace SalesOrderBot.Tests;

public class ChangeRequestAndIntakeTests
{
    private readonly ChangeRequestRouter _router = new();
    private readonly IntakeChannelPolicy _intake = new();

    [Fact(DisplayName = "TC-032 Route item addition request to manual process")]
    public void TC_032_RouteItemAdditionRequestToManualProcess()
    {
        var kind = _router.Classify("Order update", "Please add item M-99 to PO-1.");
        Assert.Equal(ChangeRequestKind.ItemAddition, kind);
        Assert.True(_router.ShouldRouteToManual(kind));
    }

    [Fact(DisplayName = "TC-033 Route quantity change request to manual process")]
    public void TC_033_RouteQuantityChangeRequestToManualProcess()
    {
        var kind = _router.Classify("Re: order", "Please change quantity to 12 on PO-1.");
        Assert.Equal(ChangeRequestKind.QuantityChange, kind);
        Assert.True(_router.ShouldRouteToManual(kind));
    }

    [Fact(DisplayName = "TC-034 Reject cancellation request as out of scope")]
    public void TC_034_RejectCancellationRequestAsOutOfScope()
    {
        var kind = _router.Classify("Cancellation", "Please cancel PO-1 immediately.");
        Assert.Equal(ChangeRequestKind.Cancellation, kind);
        Assert.True(_router.ShouldRouteToManual(kind));
    }

    [Fact(DisplayName = "TC-035 Do not misclassify follow-up email as new order")]
    public void TC_035_DoNotMisclassifyFollowUpEmailAsNewOrder()
    {
        Assert.True(_router.IsLikelyFollowUp("Re: PO-1 status"));
        var kind = _router.Classify("Re: PO-1 status", "just checking the ETA, thanks.");
        Assert.Equal(ChangeRequestKind.FollowUp, kind);
    }

    [Fact(DisplayName = "TC-036 Process approved simplified template")]
    public void TC_036_ProcessApprovedSimplifiedTemplate()
    {
        var body = "PO Number: 1\nCustomer: A\nCountry: DE\nMaterial: M\nQuantity: 1";
        Assert.True(new EmailIntake().IsSimplifiedTwoColumnTemplate(body));
    }

    [Fact(DisplayName = "TC-037 Continue supporting current template")]
    public void TC_037_ContinueSupportingCurrentTemplate()
    {
        var body = "PO Number: 1\nCustomer: A\nShip-to Country: DE\nMaterial: M\nQuantity: 1";
        Assert.True(new EmailIntake().IsStandardTemplate(body));
    }

    [Fact(DisplayName = "TC-039 Record email-based intake as current operating model")]
    public void TC_039_RecordEmailBasedIntakeAsCurrentOperatingModel()
        => Assert.True(_intake.IsCurrentOperatingModel(Channel.Email));

    [Fact(DisplayName = "TC-040 Document UI as future redesign dependency")]
    public void TC_040_DocumentUiAsFutureRedesignDependency()
        => Assert.True(_intake.IsFutureRedesignDependency(Channel.Ui));

    [Fact(DisplayName = "TC-041 Reject unsupported portal intake in current scope")]
    public void TC_041_RejectUnsupportedPortalIntakeInCurrentScope()
        => Assert.False(_intake.IsInScopeToday(Channel.Portal));
}
