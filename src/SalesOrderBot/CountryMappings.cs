namespace SalesOrderBot;

/// <summary>
/// BR-03 / FR-003 / FR-004 / US-003 / US-004 — country-based sold-to ID and
/// currency selection rules. Also covers TC-009..TC-016.
/// </summary>
public class CountryMappings
{
    private static readonly Dictionary<string, string> CountryToSoldTo = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DE"] = "DE-1000",       // TC-009 Germany
        ["GB"] = "GB-2000",
        ["UK"] = "GB-2000",
        ["FR"] = "FR-3000",
        ["SE"] = "SE-4000",       // TC-016 Sweden exception sold-to
        ["IT"] = "IT-5000",
        ["ES"] = "ES-6000",
        ["NL"] = "NL-7000",
        ["US"] = "US-9000"
    };

    /// <summary>Country-specific Customer-Business-Number (CBN) mapping (TC-010).</summary>
    private static readonly Dictionary<string, string> CountryToCbn = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DE"] = "CBN-DE-01",
        ["GB"] = "CBN-GB-02",
        ["FR"] = "CBN-FR-03",
        ["SE"] = "CBN-SE-EX",     // exception
        ["IT"] = "CBN-IT-05",
        ["US"] = "CBN-US-99"
    };

    private static readonly Dictionary<string, string> CountryToCurrency = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DE"] = "EUR",            // TC-013
        ["FR"] = "EUR",
        ["IT"] = "EUR",
        ["ES"] = "EUR",
        ["NL"] = "EUR",
        ["GB"] = "GBP",            // TC-014 exception currency for UK
        ["UK"] = "GBP",
        ["SE"] = "SEK",            // TC-016 Sweden exception
        ["US"] = "USD"
    };

    /// <summary>FR-003 / US-003 — resolve sold-to from ship-to country. Returns null when unmapped (TC-011).</summary>
    public string? ResolveSoldToId(string countryCode)
        => CountryToSoldTo.TryGetValue((countryCode ?? "").Trim(), out var id) ? id : null;

    /// <summary>FR-004 / US-004 — resolve currency from country. Null when unmapped (TC-015).</summary>
    public string? ResolveCurrency(string countryCode)
        => CountryToCurrency.TryGetValue((countryCode ?? "").Trim(), out var cur) ? cur : null;

    /// <summary>TC-010 — CBN code per country.</summary>
    public string? ResolveCbn(string countryCode)
        => CountryToCbn.TryGetValue((countryCode ?? "").Trim(), out var cbn) ? cbn : null;

    /// <summary>TC-012 — sold-to and ship-to use the same country mapping by default.</summary>
    public bool SoldToAndShipToShareCountry(string countryCode)
        => ResolveSoldToId(countryCode) is not null;

    /// <summary>TC-011 — explicit predicate for unmapped country.</summary>
    public bool IsCountryMapped(string countryCode)
        => ResolveSoldToId(countryCode) is not null && ResolveCurrency(countryCode) is not null;
}
