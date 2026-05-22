using Xunit;

namespace SalesOrderBot.Tests;

public class TemplateParserTests
{
    private readonly TemplateParser _sut = new();

    [Fact(DisplayName = "TC-005 Extract all required fields from valid template")]
    public void TC_005_ExtractAllRequiredFieldsFromValidTemplate()
    {
        var body = "PO Number: 12345\nCustomer: Acme\nShip-to Country: DE\n" +
                   "Ship-to City: 10115 Berlin\nMaterial: M-1\nQuantity: 7\nPO Date: 2025-08-15";
        var req = _sut.Parse(body);
        Assert.Equal("12345", req.PoNumber);
        Assert.Equal("Acme", req.CustomerName);
        Assert.Equal("DE", req.ShipToCountry);
        Assert.Equal("M-1", req.Material);
        Assert.Equal(7, req.Quantity);
        Assert.Equal(new DateTime(2025, 8, 15), req.PoDate);
    }

    [Fact(DisplayName = "TC-006 Split postal code and city correctly")]
    public void TC_006_SplitPostalCodeAndCityCorrectly()
    {
        var (zip, city) = _sut.SplitPostalCodeAndCity("10115 Berlin");
        Assert.Equal("10115", zip);
        Assert.Equal("Berlin", city);
    }

    [Fact(DisplayName = "TC-007 Reject request with missing quantity")]
    public void TC_007_RejectRequestWithMissingQuantity()
    {
        var body = "PO Number: 1\nCustomer: A\nShip-to Country: DE\nMaterial: M\nQuantity: ";
        var req = _sut.Parse(body);
        var outcome = _sut.ValidateExtractedFields(req);
        Assert.False(outcome.IsValid);
        Assert.Contains(outcome.Errors, e => e.Contains("Quantity"));
    }

    [Fact(DisplayName = "TC-008 Handle malformed PO date")]
    public void TC_008_HandleMalformedPoDate()
    {
        Assert.False(_sut.TryParsePoDate("not-a-date", out _));
        Assert.True(_sut.TryParsePoDate("2025-01-31", out var dt));
        Assert.Equal(2025, dt.Year);
    }
}
