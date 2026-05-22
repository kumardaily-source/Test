using Xunit;

namespace SalesOrderBot.Tests;

public class SapOrderCreatorTests
{
    private static SapOrderCreator NewSut(ISapClient sap)
        => new(sap, new CountryMappings());

    private static OrderRequest ValidRequest() => new()
    {
        PoNumber = "PO-1", CustomerName = "Acme",
        ShipToCountry = "DE", ShipToCity = "Berlin",
        Material = "M-1", Quantity = 5, PoDate = new DateTime(2025, 1, 1)
    };

    [Fact(DisplayName = "TC-017 Create order header with all required fields")]
    public void TC_017_CreateOrderHeaderWithAllRequiredFields()
    {
        var sut = NewSut(new FakeSap());
        var header = sut.PopulateHeader(ValidRequest(), "DE-1000", "EUR");
        Assert.Equal("DE-1000", header.SoldToId);
        Assert.Equal("EUR", header.Currency);
        Assert.Equal("PO-1", header.PoNumber);
    }

    [Fact(DisplayName = "TC-018 Block creation when sold-to ID is missing")]
    public void TC_018_BlockCreationWhenSoldToIsMissing()
    {
        var req = ValidRequest(); req.ShipToCountry = "ZZ";
        var result = NewSut(new FakeSap()).CreateOrder(req);
        Assert.False(result.Success);
        Assert.Contains("sold-to", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "TC-019 Handle SAP transaction outage")]
    public void TC_019_HandleSapTransactionOutage()
    {
        var result = NewSut(new OutageSap()).CreateOrder(ValidRequest());
        Assert.False(result.Success);
        Assert.Contains("SAP unavailable", result.ErrorMessage);
    }

    [Fact(DisplayName = "TC-020 Verify default org values")]
    public void TC_020_VerifyDefaultOrgValues()
    {
        var header = NewSut(new FakeSap()).PopulateHeader(ValidRequest(), "DE-1000", "EUR");
        Assert.Equal("OR", header.OrderType);
        Assert.Equal("1000", header.SalesOrg);
        Assert.Equal("10", header.DistributionChannel);
        Assert.Equal("00", header.Division);
    }

    [Fact(DisplayName = "TC-021 Save order with valid line item")]
    public void TC_021_SaveOrderWithValidLineItem()
    {
        var fake = new FakeSap();
        var result = NewSut(fake).CreateOrder(ValidRequest());
        Assert.True(result.Success);
        Assert.NotNull(result.SalesOrderNumber);
        Assert.Single(fake.LastLines!);
        Assert.Equal(5, fake.LastLines![0].Quantity);
    }

    [Fact(DisplayName = "TC-022 Reject zero quantity")]
    public void TC_022_RejectZeroQuantity()
    {
        var req = ValidRequest(); req.Quantity = 0;
        var result = NewSut(new FakeSap()).CreateOrder(req);
        Assert.False(result.Success);
    }

    [Fact(DisplayName = "TC-023 Reject missing material")]
    public void TC_023_RejectMissingMaterial()
    {
        var req = ValidRequest(); req.Material = "";
        var result = NewSut(new FakeSap()).CreateOrder(req);
        Assert.False(result.Success);
    }

    [Fact(DisplayName = "TC-024 Handle large quantity value")]
    public void TC_024_HandleLargeQuantityValue()
    {
        var req = ValidRequest(); req.Quantity = 1_000_000;
        var result = NewSut(new FakeSap()).CreateOrder(req);
        Assert.True(result.Success);
    }

    private class FakeSap : ISapClient
    {
        public IReadOnlyList<SapOrderLineItem>? LastLines;
        public SapOrderResult SaveOrder(SapOrderHeader header, IReadOnlyList<SapOrderLineItem> items)
        {
            LastLines = items;
            return new SapOrderResult { Success = true, SalesOrderNumber = "SO-9001" };
        }
    }

    private class OutageSap : ISapClient
    {
        public SapOrderResult SaveOrder(SapOrderHeader header, IReadOnlyList<SapOrderLineItem> items)
            => throw new SapTransactionException("connection refused");
    }
}
