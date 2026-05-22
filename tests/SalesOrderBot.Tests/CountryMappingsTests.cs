using Xunit;

namespace SalesOrderBot.Tests;

public class CountryMappingsTests
{
    private readonly CountryMappings _sut = new();

    [Fact(DisplayName = "TC-009 Map Germany to correct sold-to ID")]
    public void TC_009_MapGermanyToCorrectSoldToId()
        => Assert.Equal("DE-1000", _sut.ResolveSoldToId("DE"));

    [Fact(DisplayName = "TC-010 Apply country-specific CBN mapping")]
    public void TC_010_ApplyCountrySpecificCbnMapping()
    {
        Assert.Equal("CBN-DE-01", _sut.ResolveCbn("DE"));
        Assert.Equal("CBN-GB-02", _sut.ResolveCbn("GB"));
    }

    [Fact(DisplayName = "TC-011 Reject unmapped country")]
    public void TC_011_RejectUnmappedCountry()
    {
        Assert.Null(_sut.ResolveSoldToId("ZZ"));
        Assert.False(_sut.IsCountryMapped("ZZ"));
    }

    [Fact(DisplayName = "TC-012 Maintain same-country sold-to and ship-to")]
    public void TC_012_MaintainSameCountrySoldToAndShipTo()
        => Assert.True(_sut.SoldToAndShipToShareCountry("DE"));

    [Fact(DisplayName = "TC-013 Set Euro for Germany")]
    public void TC_013_SetEuroForGermany()
        => Assert.Equal("EUR", _sut.ResolveCurrency("DE"));

    [Fact(DisplayName = "TC-014 Set exception currency for UK")]
    public void TC_014_SetExceptionCurrencyForUk()
        => Assert.Equal("GBP", _sut.ResolveCurrency("UK"));

    [Fact(DisplayName = "TC-015 Reject missing currency rule")]
    public void TC_015_RejectMissingCurrencyRule()
        => Assert.Null(_sut.ResolveCurrency("ZZ"));

    [Fact(DisplayName = "TC-016 Handle Sweden exception")]
    public void TC_016_HandleSwedenException()
    {
        Assert.Equal("SE-4000", _sut.ResolveSoldToId("SE"));
        Assert.Equal("SEK", _sut.ResolveCurrency("SE"));
    }
}
